using OpenLibrary.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OpenLibrary.Infrastructure.External
{
    public class OpenLibraryClient : IOpenLibraryClient
    {
        private readonly HttpClient _http;
        public OpenLibraryClient(HttpClient http) => _http = http;

        public async Task<string?> GetCoverUrlAsync(string isbn)
        {
            var url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json";
            var json = await _http.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);
            var key = $"ISBN:{isbn}";

            if (!doc.RootElement.TryGetProperty(key, out var node))
                return null;

            if (node.TryGetProperty("cover", out var cover) &&
                cover.TryGetProperty("large", out var large))
                return large.GetString();

            if (node.TryGetProperty("cover", out var cover2) &&
                cover2.TryGetProperty("medium", out var medium))
                return medium.GetString();

            return null;
        }
    }
}
