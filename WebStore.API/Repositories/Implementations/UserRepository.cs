using Microsoft.EntityFrameworkCore;
using WebStore.API.Data;
using WebStore.API.Models;
using WebStore.API.Repositories.Interfaces;

namespace WebStore.API.Repositories.Implementations;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
    }

    public async Task<bool> IsEmailUniqueAsync(string email)
    {
        return !await _dbSet.AnyAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<bool> IsUsernameUniqueAsync(string username)
    {
        return !await _dbSet.AnyAsync(u => u.Username.ToLower() == username.ToLower());
    }

    public override async Task<User?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
