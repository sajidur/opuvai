using CleanProject.Application.DTOs;

namespace CleanProject.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<int> RegisterAsync(LoginRequest request);
}
