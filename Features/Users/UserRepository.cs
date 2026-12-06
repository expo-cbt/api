using ExpoCbtApi.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpoCbtApi.Features.Users;

public class UserRepository(AppDbContext context) : IUserRepository
{
    private readonly AppDbContext _ctx = context;

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _ctx.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _ctx.Users.ToListAsync();
    }

    public async Task<User> CreateAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(int id, User user)
    {
        var existing = await _ctx.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (existing == null) return null;

        existing.Name = user.Name;
        existing.Email = user.Email;
        existing.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return false;

        _ctx.Users.Remove(user);
        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _ctx.Users.AnyAsync(u => u.Email == email);
    }
}
