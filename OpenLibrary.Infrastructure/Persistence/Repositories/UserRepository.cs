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
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public Task<AppUser?> GetByUsernameAsync(string username)
            => _db.Users.FirstOrDefaultAsync(u => u.Username == username);

        public async Task AddAsync(AppUser user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
    }
}
