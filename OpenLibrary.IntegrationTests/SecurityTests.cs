using FluentAssertions;
using System.Net;

namespace OpenLibrary.IntegrationTests
{
    public class SecurityTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public SecurityTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAuthors_WithoutToken_ShouldReturn401()
        {
            var res = await _client.GetAsync("/api/authors");
            res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
