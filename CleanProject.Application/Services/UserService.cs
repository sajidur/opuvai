using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserSummaryResponse> UpdatePermissionsAsync(UserPermissionRequest request, string currentUserId)
    {
        if (!int.TryParse(request.UserId, out int uId)) throw new Exception("Invalid User Id format");

        var user = await _userRepository.GetByIdAsync(uId);
        if (user == null) throw new Exception("User not found");

        user.EmployeeName = request.EmployeeName;
        user.Designation = request.Designation;
        if (!string.IsNullOrEmpty(request.Password)) user.Password = request.Password;

        user.HasDashboardAccess = request.HasDashboardAccess;
        user.HasExpenditureAccess = request.HasExpenditureAccess;
        user.HasReportAccess = request.HasReportAccess;
        user.HasCreateProjectAccess = request.HasCreateProjectAccess;
        user.HasSettingsAccess = request.HasSettingsAccess;
        user.HasAllEditAccess = request.HasAllEditAccess;
        user.UpdatedBy = currentUserId;
        user.UpdatedDate = DateTime.Now;

        await _userRepository.UpdateAsync(user);
        
        return new UserSummaryResponse(
            user.Id.ToString(),
            user.EmployeeName,
            user.Designation,
            user.HasDashboardAccess,
            user.HasExpenditureAccess,
            user.HasReportAccess,
            user.HasCreateProjectAccess,
            user.HasSettingsAccess,
            user.HasAllEditAccess
        );
    }

    public async Task<UserSummaryResponse?> GetUserAsync(string userId)
    {
        if (int.TryParse(userId, out int uId))
        {
            var user = await _userRepository.GetByIdAsync(uId);
            if (user == null) return null;

            return new UserSummaryResponse(
                user.Id.ToString(),
                user.EmployeeName,
                user.Designation,
                user.HasDashboardAccess,
                user.HasExpenditureAccess,
                user.HasReportAccess,
                user.HasCreateProjectAccess,
                user.HasSettingsAccess,
                user.HasAllEditAccess
            );
        }
        return null;
    }

    public async Task<IEnumerable<UserSummaryResponse>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(user => new UserSummaryResponse(
            user.Id.ToString(),
            user.EmployeeName,
            user.Designation,
            user.HasDashboardAccess,
            user.HasExpenditureAccess,
            user.HasReportAccess,
            user.HasCreateProjectAccess,
            user.HasSettingsAccess,
            user.HasAllEditAccess
        ));
    }

    public async Task DeleteUserAsync(string userId)
    {
        if (int.TryParse(userId, out int uId))
        {
            await _userRepository.DeleteAsync(uId);
        }
    }
}
