using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class AuthorResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
