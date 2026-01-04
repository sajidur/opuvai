namespace CleanProject.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(string userId, string userName, int projectId, int areaOfficeId);
}
