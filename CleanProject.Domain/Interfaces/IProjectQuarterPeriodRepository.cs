using CleanProject.Domain.Entities;

namespace CleanProject.Domain.Interfaces;

public interface IProjectQuarterPeriodRepository
{
    Task<ProjectQuarterPeriod> AddAsync(ProjectQuarterPeriod entity);
    Task<ProjectQuarterPeriod> UpdateAsync(ProjectQuarterPeriod entity);
    Task<ProjectQuarterPeriod?> GetByProjectIdAsync(int projectId);
    Task DeleteAsync(int projectId);
}
