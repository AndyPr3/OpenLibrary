using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace OpenLibrary.IntegrationTests
{
    public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AuthControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_ShouldReturnToken()
        {
            var res = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                username = "admin",
                password = "Admin123"
            });

            res.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
            body.Should().NotBeNull();
            body!.Token.Should().NotBeNullOrWhiteSpace();
        }

        private class LoginResponse
        {
            public string Token { get; set; } = "";
            public int ExpiresInMinutes { get; set; }
        }
    }
}
