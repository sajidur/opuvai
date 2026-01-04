using CleanProject.Domain.Entities;

namespace CleanProject.Domain.Interfaces;

public interface IProjectRepository
{
    Task<Project> AddAsync(Project project);
    Task<Project?> GetByIdAsync(int id);
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project> UpdateAsync(Project project);
    Task DeleteAsync(int id);
}
