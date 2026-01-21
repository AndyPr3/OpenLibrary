using CsvHelper;
using OpenLibrary.Application.Common;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Entities;
using OpenLibrary.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _books;
        private readonly IAuthorRepository _authors;
        private readonly IIsbnValidator _isbn;
        private readonly IOpenLibraryClient _openLibrary;

        public BookService(IBookRepository books, IAuthorRepository authors, IIsbnValidator isbn, IOpenLibraryClient openLibrary)
        {
            _books = books;
            _authors = authors;
            _isbn = isbn;
            _openLibrary = openLibrary;
        }

        public async Task<PagedResult<BookResponse>> GetAsync(BookQuery q)
        {
            var page = q.Page <= 0 ? 1 : q.Page;
            var size = q.PageSize <= 0 ? 10 : q.PageSize;

            // Normaliza filtros (si llegan)
            var title = string.IsNullOrWhiteSpace(q.Title) ? null : TextNormalizer.Normalize(q.Title);
            var authorName = string.IsNullOrWhiteSpace(q.AuthorName) ? null : TextNormalizer.Normalize(q.AuthorName);

            var (items, total) = await _books.GetPagedAsync(page, size, title, authorName);

            return new PagedResult<BookResponse>
            {
                Page = page,
                PageSize = size,
                Total = total,
                Items = items.Select(b => new BookResponse
                {
                    Id = b.Id,
                    Isbn = b.Isbn,
                    Title = b.Title,
                    PublicationYear = b.PublicationYear,
                    CoverUrl = b.CoverUrl,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author.Name
                }).ToList()
            };
        }

        public async Task<BookResponse> GetByIdAsync(Guid id)
        {
            var book = await _books.GetByIdAsync(id) ?? throw new NotFoundException("Libro no encontrado.");

            return new BookResponse
            {
                Id = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                PublicationYear = book.PublicationYear,
                CoverUrl = book.CoverUrl,
                AuthorId = book.AuthorId,
                AuthorName = book.Author.Name
            };
        }

        public async Task<BookResponse> CreateAsync(CreateBookRequest req)
        {
            var isbn = req.Isbn?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(isbn)) throw new DomainException("ISBN requerido.");

            var ok = await _isbn.IsValidAsync(isbn);
            if (!ok) throw new DomainException($"ISBN inválido: {isbn}");

            var title = TextNormalizer.Normalize(req.Title);
            var authorName = TextNormalizer.Normalize(req.AuthorName);

            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title requerido.");
            if (string.IsNullOrWhiteSpace(authorName)) throw new DomainException("AuthorName requerido.");

            var existingIsbn = await _books.GetByIsbnAsync(isbn);
            if (existingIsbn != null) throw new DomainException("Ya existe un libro con ese ISBN.");

            var author = await _authors.GetByNameAsync(authorName);
            if (author == null)
            {
                author = new Author { Id = Guid.NewGuid(), Name = authorName };
                await _authors.AddAsync(author);
            }

            var coverUrl = await _openLibrary.GetCoverUrlAsync(isbn);

            var book = new Book
            {
                Id = Guid.NewGuid(),
                Isbn = isbn,
                Title = title,
                PublicationYear = req.PublicationYear,
                CoverUrl = coverUrl,
                AuthorId = author.Id,
                Author = author
            };

            await _books.AddAsync(book);

            return new BookResponse
            {
                Id = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                PublicationYear = book.PublicationYear,
                CoverUrl = book.CoverUrl,
                AuthorId = author.Id,
                AuthorName = author.Name
            };
        }

        public async Task<BookResponse> PatchAsync(Guid id, UpdateBookRequest req)
        {
            var book = await _books.GetByIdAsync(id) ?? throw new NotFoundException("Libro no encontrado.");

            // ISBN
            if (req.Isbn != null)
            {
                var isbn = req.Isbn.Trim();
                if (string.IsNullOrWhiteSpace(isbn)) throw new DomainException("ISBN inválido.");

                var ok = await _isbn.IsValidAsync(isbn);
                if (!ok) throw new DomainException($"ISBN inválido: {isbn}");

                var existingIsbn = await _books.GetByIsbnAsync(isbn);
                if (existingIsbn != null && existingIsbn.Id != id) throw new DomainException("ISBN ya usado por otro libro.");

                book.Isbn = isbn;
                book.CoverUrl = await _openLibrary.GetCoverUrlAsync(isbn);
            }

            // Title
            if (req.Title != null)
            {
                var title = TextNormalizer.Normalize(req.Title);
                if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title inválido.");
                book.Title = title;
            }

            // PublicationYear
            if (req.PublicationYear.HasValue)
                book.PublicationYear = req.PublicationYear.Value;

            // AuthorName
            if (req.AuthorName != null)
            {
                var authorName = TextNormalizer.Normalize(req.AuthorName);
                if (string.IsNullOrWhiteSpace(authorName)) throw new DomainException("AuthorName inválido.");

                var author = await _authors.GetByNameAsync(authorName);
                if (author == null)
                {
                    author = new Author { Id = Guid.NewGuid(), Name = authorName };
                    await _authors.AddAsync(author);
                }

                book.AuthorId = author.Id;
            }

            await _books.UpdateAsync(book);

            // recargar para respuesta (incluye Author)
            var updated = await _books.GetByIdAsync(id) ?? throw new NotFoundException("Libro no encontrado.");

            return new BookResponse
            {
                Id = updated.Id,
                Isbn = updated.Isbn,
                Title = updated.Title,
                PublicationYear = updated.PublicationYear,
                CoverUrl = updated.CoverUrl,
                AuthorId = updated.AuthorId,
                AuthorName = updated.Author.Name
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var book = await _books.GetByIdAsync(id) ?? throw new NotFoundException("Libro no encontrado.");
            await _books.DeleteAsync(book);
        }

        public Task<bool> ValidateIsbnAsync(string isbn) => _isbn.IsValidAsync(isbn.Trim());

        public async Task<BulkUploadResult> UploadCsvAsync(Stream csvStream)
        {
            var result = new BulkUploadResult();

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            List<CsvBookRow> rows;
            try
            {
                rows = csv.GetRecords<CsvBookRow>().ToList();
            }
            catch (Exception ex)
            {
                throw new DomainException($"CSV inválido: {ex.Message}");
            }

            result.Total = rows.Count;

            var index = 1; // para reporte simple
            foreach (var r in rows)
            {
                try
                {
                    var req = new CreateBookRequest
                    {
                        Isbn = r.isbn,
                        Title = r.title,
                        PublicationYear = r.publicationYear,
                        AuthorName = r.authorName
                    };

                    await CreateAsync(req);
                    result.Success++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Fila {index} (ISBN {r.isbn}): {ex.Message}");
                }
                index++;
            }

            return result;
        }
    }
}
