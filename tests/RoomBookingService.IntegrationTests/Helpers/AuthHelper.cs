using RoomBookingService.Api.Contracts.Auth;

namespace RoomBookingService.IntegrationTests.Helpers;

public static class AuthHelper
{
    public static async Task<string> GetTokenAsync(HttpClient client, string role)
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await client.PostAsJsonAsync("/dummyLogin", new
        {
            role
        }, ct);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: ct);
        tokenResponse.Should().NotBeNull();
        tokenResponse!.Token.Should().NotBeNullOrWhiteSpace();

        return tokenResponse.Token;
    }
}
