using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class ProjectQuarterPeriodService : IProjectQuarterPeriodService
{
    private readonly IProjectQuarterPeriodRepository _repository;

    public ProjectQuarterPeriodService(IProjectQuarterPeriodRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectQuarterPeriodRequest> CreateOrUpdateAsync(ProjectQuarterPeriodRequest request, string userId)
    {
        var existing = await _repository.GetByProjectIdAsync(request.ProjectID);
        
        if (existing != null)
        {
            UpdateFields(existing, request, userId);
            await _repository.UpdateAsync(existing);
            return request;
        }

        var entity = new ProjectQuarterPeriod
        {
            ProjectID = request.ProjectID,
            CreatedBy = userId
        };
        UpdateFields(entity, request, userId);
        
        await _repository.AddAsync(entity);
        return request;
    }

    public async Task<ProjectQuarterPeriodRequest?> GetByProjectIdAsync(int projectId)
    {
        var entity = await _repository.GetByProjectIdAsync(projectId);
        if (entity == null) return null;

        return MapToRequest(entity);
    }

    public async Task DeleteAsync(int projectId)
    {
        await _repository.DeleteAsync(projectId);
    }

    private ProjectQuarterPeriodRequest MapToRequest(ProjectQuarterPeriod entity)
    {
        return new ProjectQuarterPeriodRequest(
            entity.ProjectID,
            entity.Y1Q1Start, entity.Y1Q1End,
            entity.Y1Q2Start, entity.Y1Q2End,
            entity.Y1Q3Start, entity.Y1Q3End,
            entity.Y1Q4Start, entity.Y1Q4End,
            entity.Y2Q1Start, entity.Y2Q1End,
            entity.Y2Q2Start, entity.Y2Q2End,
            entity.Y2Q3Start, entity.Y2Q3End,
            entity.Y2Q4Start, entity.Y2Q4End,
            entity.Y3Q1Start, entity.Y3Q1End,
            entity.Y3Q2Start, entity.Y3Q2End,
            entity.Y3Q3Start, entity.Y3Q3End,
            entity.Y3Q4Start, entity.Y3Q4End
        );
    }

    private void UpdateFields(ProjectQuarterPeriod e, ProjectQuarterPeriodRequest r, string userId)
    {
        e.Y1Q1Start = r.Y1Q1Start; e.Y1Q1End = r.Y1Q1End;
        e.Y1Q2Start = r.Y1Q2Start; e.Y1Q2End = r.Y1Q2End;
        e.Y1Q3Start = r.Y1Q3Start; e.Y1Q3End = r.Y1Q3End;
        e.Y1Q4Start = r.Y1Q4Start; e.Y1Q4End = r.Y1Q4End;
        e.Y2Q1Start = r.Y2Q1Start; e.Y2Q1End = r.Y2Q1End;
        e.Y2Q2Start = r.Y2Q2Start; e.Y2Q2End = r.Y2Q2End;
        e.Y2Q3Start = r.Y2Q3Start; e.Y2Q3End = r.Y2Q3End;
        e.Y2Q4Start = r.Y2Q4Start; e.Y2Q4End = r.Y2Q4End;
        e.Y3Q1Start = r.Y3Q1Start; e.Y3Q1End = r.Y3Q1End;
        e.Y3Q2Start = r.Y3Q2Start; e.Y3Q2End = r.Y3Q2End;
        e.Y3Q3Start = r.Y3Q3Start; e.Y3Q3End = r.Y3Q3End;
        e.Y3Q4Start = r.Y3Q4Start; e.Y3Q4End = r.Y3Q4End;
        e.UpdatedBy = userId;
        e.UpdatedDate = DateTime.Now;
    }
}
