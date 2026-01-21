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
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _db;

        public BookRepository(AppDbContext db) => _db = db;

        public Task<Book?> GetByIdAsync(Guid id)
            => _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);

        public Task<Book?> GetByIsbnAsync(string isbn)
            => _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Isbn == isbn);

        public async Task<(IReadOnlyList<Book> Items, int Total)> GetPagedAsync(int page, int pageSize, string? title, string? authorName)
        {
            var query = _db.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));

            if (!string.IsNullOrWhiteSpace(authorName))
                query = query.Where(b => b.Author.Name.Contains(authorName));

            query = query.OrderBy(b => b.Title);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task AddAsync(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _db.Books.Update(book);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
        }
    }
}
