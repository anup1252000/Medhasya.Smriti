using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
}
