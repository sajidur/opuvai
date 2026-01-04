using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IProjectQuarterPeriodService
{
    Task<ProjectQuarterPeriodRequest> CreateOrUpdateAsync(ProjectQuarterPeriodRequest request, string userId);
    Task<ProjectQuarterPeriodRequest?> GetByProjectIdAsync(int projectId);
    Task DeleteAsync(int projectId);
}
