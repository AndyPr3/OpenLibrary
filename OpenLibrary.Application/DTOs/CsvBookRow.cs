using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class CsvBookRow
    {
        public string isbn { get; set; } = null!;
        public string title { get; set; } = null!;
        public int publicationYear { get; set; }
        public string authorName { get; set; } = null!;
    }
}
