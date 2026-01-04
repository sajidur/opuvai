namespace CleanProject.Application.DTOs;
public record ProjectResponse(int ProjectID, string ProjectDesc, int DonorID, DateTime StartDate, DateTime EndDate);
