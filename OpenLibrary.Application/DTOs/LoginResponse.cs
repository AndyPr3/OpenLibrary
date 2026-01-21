using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public int ExpiresInMinutes { get; set; }
    }
}
