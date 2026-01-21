using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;

namespace OpenLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }
        
        //[HttpPost("login")]
        //public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
        //    => Ok(await _auth.LoginAsync(req));

        [HttpGet("/login")]
        public async Task<ActionResult<LoginResponse>> LoginAlias([FromQuery] string username, [FromQuery] string password)
            => Ok(await _auth.LoginAsync(new LoginRequest { Username = username, Password = password }));
    }
}
