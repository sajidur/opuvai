using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectRequest> CreateAsync(ProjectRequest request, string userId);
    Task<ProjectRequest?> GetByIdAsync(int id);
    Task<IEnumerable<ProjectRequest>> GetAllAsync();
    Task<ProjectRequest> UpdateAsync(int id, ProjectRequest request, string userId);
    Task DeleteAsync(int id);
}
