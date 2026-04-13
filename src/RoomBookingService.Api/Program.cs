using System.Text;
using System.Reflection;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using RoomBookingService.Api.Domain.Constants;
using RoomBookingService.Api.Domain.Entities;
using RoomBookingService.Api.Infrastructure.Auth;
using RoomBookingService.Api.Infrastructure.Persistence;
using RoomBookingService.Api.Services.Auth;
using RoomBookingService.Api.Services.Bookings;
using RoomBookingService.Api.Services.Rooms;
using RoomBookingService.Api.Services.Schedules;
using RoomBookingService.Api.Services.Slots;
using RoomBookingService.Conference.Abstractions;
using RoomBookingService.Conference.Services;

var builder = WebApplication.CreateBuilder(args);
var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);

builder.WebHost.UseUrls("http://0.0.0.0:8080");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    const string schemeId = "Bearer";

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RoomBookingService API",
        Version = "v1"
    });

    options.AddSecurityDefinition(schemeId, new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Insert the JWT token:"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(schemeId, document)] = []
        });

    options.IncludeXmlComments(xmlFilePath, includeControllerXmlComments: true);
});

// Services DI.
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ISlotService, SlotService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IConferenceLinkService, FakeConferenceLinkService>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() ?? throw new InvalidOperationException("Jwt settings are missing.");

if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
{
    throw new InvalidOperationException("Jwt:SecretKey is missing.");
}

if (Encoding.UTF8.GetByteCount(jwtOptions.SecretKey) < 32)
{
    throw new InvalidOperationException("Jwt:SecretKey must be at least 32 bytes long.");
}

builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            RoleClaimType = "role",
            NameClaimType = "user_id"
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    const int maxRetries = 10;
    var delay = TimeSpan.FromSeconds(3);

    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            dbContext.Database.Migrate();
            break;
        }
        catch (Exception ex) when (attempt < maxRetries)
        {
            Console.WriteLine(
                $"Database migration attempt {attempt} failed: {ex.Message}. " +
                $"Retrying in {delay.TotalSeconds} seconds...");
            Thread.Sleep(delay);
        }
    }

    if (!await dbContext.Users.AnyAsync(u => u.Id == SystemUsers.AdminId))
    {
        dbContext.Users.Add(new User
        {
            Id = SystemUsers.AdminId,
            Email = "admin@dummy.local",
            Role = Roles.Admin,
            CreatedAt = DateTime.UtcNow
        });
    }

    if (!await dbContext.Users.AnyAsync(u => u.Id == SystemUsers.UserId))
    {
        dbContext.Users.Add(new User
        {
            Id = SystemUsers.UserId,
            Email = "user@dummy.local",
            Role = Roles.User,
            CreatedAt = DateTime.UtcNow
        });
    }

    await dbContext.SaveChangesAsync();
}

app.Run();
