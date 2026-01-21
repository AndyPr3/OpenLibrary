using OpenLibrary.Application.DTOs;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenGenerator _jwt;

        public AuthService(IUserRepository users, IPasswordHasher hasher, IJwtTokenGenerator jwt)
        {
            _users = users;
            _hasher = hasher;
            _jwt = jwt;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                throw new DomainException("Username y Password son requeridos.");

            var user = await _users.GetByUsernameAsync(req.Username);
            if (user is null) throw new UnauthorizedDomainException("Credenciales inválidas.");

            if (!_hasher.Verify(req.Password, user.PasswordHash))
                throw new UnauthorizedDomainException("Credenciales inválidas.");

            var token = _jwt.Generate(user.Username);
            return new LoginResponse { Token = token, ExpiresInMinutes = 60 };
        }
    }
}
