using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class UpdateBookRequest
    {
        public string? Isbn { get; set; }
        public string? Title { get; set; }
        public int? PublicationYear { get; set; }
        public string? AuthorName { get; set; }
    }
}
