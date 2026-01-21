using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class BookResponse
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; }

        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
    }
}
