using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class CreateBookRequest
    {
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int PublicationYear { get; set; }
        public string AuthorName { get; set; } = null!;
    }
}
