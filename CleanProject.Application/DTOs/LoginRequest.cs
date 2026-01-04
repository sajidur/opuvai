namespace CleanProject.Application.DTOs;

public record LoginRequest(string Username, string Password, int ProjectId, int AreaOfficeId);
