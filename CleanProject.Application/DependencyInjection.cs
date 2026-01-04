using CleanProject.Application.Interfaces;
using CleanProject.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CleanProject.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IProjectQuarterPeriodService, ProjectQuarterPeriodService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IMappingService, MappingService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}
