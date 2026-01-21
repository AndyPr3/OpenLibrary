using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;

namespace OpenLibrary.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authors;

        public AuthorsController(IAuthorService authors)
        {
            _authors = authors;
        }
        
        [HttpGet]        
        public async Task<ActionResult<PagedResult<AuthorResponse>>> Get([FromQuery] PaginationQuery q)
            => Ok(await _authors.GetAsync(q));
        
        [HttpPost]        
        public async Task<ActionResult<AuthorResponse>> Create([FromBody] CreateAuthorRequest req)
            => Ok(await _authors.CreateAsync(req));
        
        [HttpPatch("{id:guid}")]        
        public async Task<ActionResult<AuthorResponse>> Patch(Guid id, [FromBody] UpdateAuthorRequest req)
            => Ok(await _authors.PatchAsync(id, req));
        
        [HttpDelete("{id:guid}")]        
        public async Task<IActionResult> Delete(Guid id)
        {
            await _authors.DeleteAsync(id);
            return NoContent();
        }
    }
}
