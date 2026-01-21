using OpenLibrary.Application.Common;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Entities;
using OpenLibrary.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResult<AuthorResponse>> GetAsync(PaginationQuery q)
        {
            var page = q.Page <= 0 ? 1 : q.Page;
            var size = q.PageSize <= 0 ? 10 : q.PageSize;

            var (items, total) = await _repo.GetPagedAsync(page, size);

            return new PagedResult<AuthorResponse>
            {
                Page = page,
                PageSize = size,
                Total = total,
                Items = items.Select(a => new AuthorResponse { Id = a.Id, Name = a.Name }).ToList()
            };
        }

        public async Task<AuthorResponse> CreateAsync(CreateAuthorRequest req)
        {
            var name = TextNormalizer.Normalize(req.Name);
            if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name requerido.");

            var exists = await _repo.GetByNameAsync(name);
            if (exists != null) throw new DomainException("Autor ya existe.");

            var author = new Author { Id = Guid.NewGuid(), Name = name };
            await _repo.AddAsync(author);

            return new AuthorResponse { Id = author.Id, Name = author.Name };
        }

        public async Task<AuthorResponse> PatchAsync(Guid id, UpdateAuthorRequest req)
        {
            var author = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Autor no encontrado.");

            if (req.Name != null)
            {
                var name = TextNormalizer.Normalize(req.Name);
                if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name inválido.");

                var exists = await _repo.GetByNameAsync(name);
                if (exists != null && exists.Id != id) throw new DomainException("Ya existe otro autor con ese nombre.");

                author.Name = name;
            }

            await _repo.UpdateAsync(author);
            return new AuthorResponse { Id = author.Id, Name = author.Name };
        }

        public async Task DeleteAsync(Guid id)
        {
            var author = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Autor no encontrado.");
            await _repo.DeleteAsync(author);
        }
    }
}
