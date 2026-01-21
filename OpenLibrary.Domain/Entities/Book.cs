using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public int PublicationYear { get; set; }
        public string? CoverUrl { get; set; }

        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}
