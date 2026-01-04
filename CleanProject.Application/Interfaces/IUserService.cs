using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IUserService
{
    Task<UserSummaryResponse> UpdatePermissionsAsync(UserPermissionRequest request, string currentUserId);
    Task<UserSummaryResponse?> GetUserAsync(string userId);
    Task<IEnumerable<UserSummaryResponse>> GetAllUsersAsync();
    Task DeleteUserAsync(string userId);
}
