global using System.Net;
global using System.Net.Http.Headers;
global using System.Net.Http.Json;

global using FluentAssertions;

global using Microsoft.AspNetCore.Hosting;
global using Microsoft.AspNetCore.Mvc.Testing;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.DependencyInjection.Extensions;

global using RoomBookingService.Api;
global using RoomBookingService.Api.Infrastructure.Persistence;

global using Testcontainers.PostgreSql;

global using Xunit;
