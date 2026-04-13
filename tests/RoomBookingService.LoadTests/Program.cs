using System.Net.Http.Json;
using System.Text.Json;

using NBomber.Contracts;
using NBomber.CSharp;
using NBomber.Http.CSharp;

var appPort = Environment.GetEnvironmentVariable("APP_PORT") ?? "8080";
var baseUrl = Environment.GetEnvironmentVariable("ROOM_BOOKING_BASE_URL") ?? $"http://localhost:{appPort}";
var roomId = Environment.GetEnvironmentVariable("ROOM_BOOKING_LOAD_ROOM_ID")
             ?? "00000000-0000-0000-0000-000000000001";
var date = Environment.GetEnvironmentVariable("ROOM_BOOKING_LOAD_DATE") ?? "2027-01-11";
var durationSeconds = int.TryParse(Environment.GetEnvironmentVariable("ROOM_BOOKING_LOAD_DURATION_SECONDS"), out var d) ? d : 60;
var warmupSeconds = int.TryParse(Environment.GetEnvironmentVariable("ROOM_BOOKING_LOAD_WARMUP_SECONDS"), out var w) ? w : 10;
var targetP95Ms = int.TryParse(Environment.GetEnvironmentVariable("ROOM_BOOKING_TARGET_P95_MS"), out var p95) ? p95 : 200;
var targetRps = int.TryParse(Environment.GetEnvironmentVariable("ROOM_BOOKING_LOAD_RPS"), out var rps) ? rps : 100;
const double targetSuccessPercent = 99.9;

using var httpClient = Http.CreateDefaultClient();

var token = await GetUserTokenAsync(httpClient, baseUrl);
var url = $"{baseUrl.TrimEnd('/')}/rooms/{roomId}/slots/list?date={date}";

var scenario = Scenario.Create("available_slots", async context =>
    await Step.Run("get_slots_list", context, async () =>
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request);

        if (response.IsSuccessStatusCode)
        {
            await using var stream = await response.Content.ReadAsStreamAsync();
            using var payload = await JsonDocument.ParseAsync(stream);

            if (!payload.RootElement.TryGetProperty("slots", out var slots) || slots.GetArrayLength() == 0)
            {
                return Response.Fail<string>(
                    statusCode: ((int)response.StatusCode).ToString(),
                    message: "GET /rooms/{roomId}/slots/list returned empty slots array");
            }

            return Response.Ok(
                payload: "ok",
                statusCode: ((int)response.StatusCode).ToString(),
                sizeBytes: response.Content.Headers.ContentLength ?? 0);
        }

        var body = await response.Content.ReadAsStringAsync();

        return Response.Fail<string>(
            statusCode: ((int)response.StatusCode).ToString(),
            message: $"GET /rooms/{{roomId}}/slots/list failed: {body}");
    }))
    .WithWarmUpDuration(TimeSpan.FromSeconds(warmupSeconds))
    .WithLoadSimulations(
        Simulation.Inject(rate: targetRps, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)))
    .WithThresholds(
        Threshold.Create("get_slots_list", step => step.Ok.Request.Percent >= targetSuccessPercent),
        Threshold.Create("get_slots_list", step => step.Ok.Latency.Percent95 <= targetP95Ms));

NBomberRunner
    .RegisterScenarios(scenario)
    .Run();

static async Task<string> GetUserTokenAsync(HttpClient httpClient, string baseUrl)
{
    var response = await httpClient.PostAsJsonAsync(
        $"{baseUrl.TrimEnd('/')}/dummyLogin",
        new { role = "user" });

    response.EnsureSuccessStatusCode();

    var payload = await response.Content.ReadFromJsonAsync<TokenResponse>(new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

    if (string.IsNullOrWhiteSpace(payload?.Token))
    {
        throw new InvalidOperationException("dummyLogin did not return token");
    }

    return payload.Token;
}

sealed class TokenResponse
{
    public string Token { get; set; } = string.Empty;
}
