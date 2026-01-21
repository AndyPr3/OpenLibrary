using OpenLibrary.Application.Interfaces;
using OpenLibrary.Infrastructure.External.IsbnSoap;

namespace OpenLibrary.Infrastructure.External
{
    public class IsbnSoapValidator : IIsbnValidator
    {
        public async Task<bool> IsValidAsync(string isbn)
        {
            bool valid = false;
            isbn = isbn?.Trim() ?? "";
            if (isbn.Length != 10 && isbn.Length != 13) return false;
            
            var client = new SBNServiceSoapTypeClient(SBNServiceSoapTypeClient.EndpointConfiguration.ISBNServiceSoap);

            if (isbn.Length == 10)
            {
                var result = await client.IsValidISBN10Async(isbn);
                valid = result.Body.IsValidISBN10Result;
            } else
            {
                var result = await client.IsValidISBN13Async(isbn);
                valid = result.Body.IsValidISBN13Result;
            }                

            return valid;
        }
    }
}
