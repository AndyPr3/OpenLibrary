using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenLibrary.Application.Common
{
    public static class TextNormalizer
    {
        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var text = input.ToUpperInvariant();

            text = Regex.Replace(text, @"\d", "");
            text = text.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();
            foreach (var c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
        }
    }
}
