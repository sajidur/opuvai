using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using CleanProject.Domain.Entities;
using CleanProject.Domain.Interfaces;

namespace CleanProject.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserProjectMappingRepository _mappingRepository;

    public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator, IUserProjectMappingRepository mappingRepository)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _mappingRepository = mappingRepository;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var users = await _userRepository.GetAllAsync();
        var user = users.FirstOrDefault(u => u.EmployeeName == request.Username); 
        
        if (user == null || user.Password != request.Password)
        {
            return null;
        }

        // Validate context
        var isValid = await _mappingRepository.IsValidMappingAsync(user.Id, request.ProjectId, request.AreaOfficeId);
        if (!isValid) return null;

        var token = _jwtTokenGenerator.GenerateToken(user.Id.ToString(), user.EmployeeName, request.ProjectId, request.AreaOfficeId);
        return new LoginResponse(token, user.Id.ToString(), user.EmployeeName);
    }

    public async Task<int> RegisterAsync(LoginRequest request)
    {
        var user = new User
        {
            Password = request.Password,
            EmployeeName = request.Username,
            Designation = "User",
            Status = "Active"
        };

        var createdUser = await _userRepository.AddAsync(user);
        return createdUser.Id;
    }
}
