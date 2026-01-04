using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectRequest> CreateAsync(ProjectRequest request, string userId)
    {
        var project = new Project
        {
            ProjectDesc = request.ProjectDesc,
            DonorID = request.DonorID,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ProjectDurationInMonth = request.Duration,
            FocalPerson = request.FocalPerson,
            CreatedBy = userId
        };

        await _projectRepository.AddAsync(project);
        return request;
    }

    public async Task<ProjectRequest?> GetByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return null;

        return new ProjectRequest(
            project.ProjectDesc,
            project.DonorID,
            project.StartDate,
            project.EndDate,
            project.ProjectDurationInMonth,
            project.FocalPerson
        );
    }

    public async Task<IEnumerable<ProjectRequest>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllAsync();
        return projects.Select(p => new ProjectRequest(
            p.ProjectDesc,
            p.DonorID,
            p.StartDate,
            p.EndDate,
            p.ProjectDurationInMonth,
            p.FocalPerson
        ));
    }

    public async Task<ProjectRequest> UpdateAsync(int id, ProjectRequest request, string userId)
    {
        var existing = await _projectRepository.GetByIdAsync(id);
        if (existing == null) throw new Exception("Project not found");

        existing.ProjectDesc = request.ProjectDesc;
        existing.DonorID = request.DonorID;
        existing.StartDate = request.StartDate;
        existing.EndDate = request.EndDate;
        existing.ProjectDurationInMonth = request.Duration;
        existing.FocalPerson = request.FocalPerson;
        existing.UpdatedBy = userId;
        existing.UpdatedDate = DateTime.Now;

        await _projectRepository.UpdateAsync(existing);
        return request;
    }

    public async Task DeleteAsync(int id)
    {
        await _projectRepository.DeleteAsync(id);
    }
}
