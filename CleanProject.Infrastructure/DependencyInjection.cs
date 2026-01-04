using CleanProject.Domain.Interfaces;
using CleanProject.Infrastructure.Authentication;
using CleanProject.Infrastructure.Data;
using CleanProject.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CleanProject.Application.Interfaces;

namespace CleanProject.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserAccountRepository>();
        services.AddScoped<IProjectRepository, CodeProjectRepository>();
        services.AddScoped<IDistrictRepository, CodeDistrictRepository>();
        services.AddScoped<IDonorRepository, CodeDonorRepository>();
        services.AddScoped<IAreaOfficeRepository, CodeAreaOfficeRepository>();
        services.AddScoped<ILedgerGroupRepository, CodeLedgerGroupRepository>();
        services.AddScoped<ILedgerSubGroupRepository, CodeLedgerSubGroupRepository>();
        services.AddScoped<ILedgerRepository, CodeLedgerRepository>();
        services.AddScoped<IProjectQuarterPeriodRepository, ProjectQuarterPeriodRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IProjectWithAreaRepository, ProjectWithAreaRepository>();
        services.AddScoped<IUserProjectMappingRepository, UserProjectMappingRepository>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
