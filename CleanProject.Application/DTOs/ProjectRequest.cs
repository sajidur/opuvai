namespace CleanProject.Application.DTOs;

public record ProjectRequest(string ProjectDesc, int DonorID, DateTime StartDate, DateTime EndDate, int Duration, string FocalPerson);
