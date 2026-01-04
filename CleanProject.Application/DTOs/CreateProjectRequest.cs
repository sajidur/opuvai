namespace CleanProject.Application.DTOs;
public record CreateProjectRequest(string ProjectDesc, int DonorID, DateTime StartDate, DateTime EndDate, int Duration, string FocalPerson);
