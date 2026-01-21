using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Interfaces
{
    public interface IOpenLibraryClient
    {
        Task<string?> GetCoverUrlAsync(string isbn);
    }
}
