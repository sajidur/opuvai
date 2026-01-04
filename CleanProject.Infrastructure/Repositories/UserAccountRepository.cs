using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class UserAccountRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    public UserAccountRepository(ApplicationDbContext context) { _context = context; }
    public async Task<User?> GetByIdAsync(int id) { return await _context.UserAccounts.FindAsync(id); }
    public async Task<User> AddAsync(User user) { _context.UserAccounts.Add(user); await _context.SaveChangesAsync(); return user; }
    public async Task<User> UpdateAsync(User user) { _context.UserAccounts.Update(user); await _context.SaveChangesAsync(); return user; }
    public async Task<IEnumerable<User>> GetAllAsync() { return await _context.UserAccounts.ToListAsync(); }
    public async Task DeleteAsync(int id)
    {
        var user = await _context.UserAccounts.FindAsync(id);
        if (user != null)
        {
            _context.UserAccounts.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
