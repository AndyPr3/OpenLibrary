using OpenLibrary.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<PagedResult<AuthorResponse>> GetAsync(PaginationQuery q);
        Task<AuthorResponse> CreateAsync(CreateAuthorRequest req);
        Task<AuthorResponse> PatchAsync(Guid id, UpdateAuthorRequest req);
        Task DeleteAsync(Guid id);
    }
}
