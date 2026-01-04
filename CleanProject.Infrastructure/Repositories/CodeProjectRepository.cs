using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanProject.Infrastructure.Repositories;

public class CodeProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;
    public CodeProjectRepository(ApplicationDbContext context) { _context = context; }
    public async Task<Project> AddAsync(Project project) { _context.Projects.Add(project); await _context.SaveChangesAsync(); return project; }
    public async Task<Project?> GetByIdAsync(int id) { return await _context.Projects.FindAsync(id); }
    public async Task<IEnumerable<Project>> GetAllAsync() { return await _context.Projects.ToListAsync(); }
    public async Task<Project> UpdateAsync(Project project) { _context.Projects.Update(project); await _context.SaveChangesAsync(); return project; }
    public async Task DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project != null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
