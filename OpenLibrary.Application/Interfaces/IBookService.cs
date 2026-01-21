using OpenLibrary.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<BookResponse>> GetAsync(BookQuery q);
        Task<BookResponse> GetByIdAsync(Guid id);
        Task<BookResponse> CreateAsync(CreateBookRequest req);
        Task<BookResponse> PatchAsync(Guid id, UpdateBookRequest req);
        Task DeleteAsync(Guid id);

        Task<bool> ValidateIsbnAsync(string isbn);
        Task<BulkUploadResult> UploadCsvAsync(Stream csvStream);
    }
}
