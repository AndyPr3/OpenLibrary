using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Entities;

namespace OpenLibrary.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]        
        public async Task<ActionResult<PagedResult<BookResponse>>> Get([FromQuery] BookQuery q)
        => Ok(await _service.GetAsync(q));

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookResponse>> GetById(Guid id)
        => Ok(await _service.GetByIdAsync(id));

        [HttpPost]        
        public async Task<ActionResult<BookResponse>> Create([FromBody] CreateBookRequest req)
        => Ok(await _service.CreateAsync(req));
        
        [HttpPatch("{id:guid}")]        
        public async Task<ActionResult<BookResponse>> Patch(Guid id, [FromBody] UpdateBookRequest req)
            => Ok(await _service.PatchAsync(id, req));        

        [HttpDelete("{id:guid}")]        
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("validation/{isbn}")]
        public async Task<ActionResult<object>> ValidateIsbn(string isbn)
        => Ok(new { isbn, isValid = await _service.ValidateIsbnAsync(isbn) });

        [HttpPost("masive")]        
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10_000_000)]
        public async Task<ActionResult<BulkUploadResult>> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("CSV requerido.");

            using var stream = file.OpenReadStream();
            return Ok(await _service.UploadCsvAsync(stream));
        }
    }
}
