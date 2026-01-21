using Microsoft.EntityFrameworkCore;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Infrastructure.Persistence.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _db;

        public AuthorRepository(AppDbContext db) => _db = db;

        public Task<Author?> GetByIdAsync(Guid id)
            => _db.Authors.FirstOrDefaultAsync(a => a.Id == id);

        public Task<Author?> GetByNameAsync(string normalizedName)
            => _db.Authors.FirstOrDefaultAsync(a => a.Name == normalizedName);

        public async Task<(IReadOnlyList<Author> Items, int Total)> GetPagedAsync(int page, int pageSize)
        {
            var query = _db.Authors.AsNoTracking().OrderBy(a => a.Name);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task AddAsync(Author author)
        {
            _db.Authors.Add(author);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            _db.Authors.Update(author);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Author author)
        {
            _db.Authors.Remove(author);
            await _db.SaveChangesAsync();
        }
    }
}
