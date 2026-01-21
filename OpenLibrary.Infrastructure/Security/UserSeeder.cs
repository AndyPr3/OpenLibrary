using OpenLibrary.Application.Interfaces;
using OpenLibrary.Domain.Entities;
using OpenLibrary.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Infrastructure.Security
{
    public class UserSeeder : IUserSeeder
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher _hasher;

        public UserSeeder(AppDbContext db, IPasswordHasher hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        public async Task SeedAsync()
        {
            if (_db.Users.Any()) return;

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                PasswordHash = _hasher.Hash("Admin123")
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
    }
}
