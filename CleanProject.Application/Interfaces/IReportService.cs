using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IReportService
{
    Task<ConsolidatedReportResponse> GetConsolidatedReportAsync(int projectId, int areaOfficeId, int year);
    Task<ConsolidatedReportResponse> GetProjectConsolidatedReportAsync(int projectId, int year);
}
