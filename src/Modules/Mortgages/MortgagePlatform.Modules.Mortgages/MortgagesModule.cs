using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;
using MortgagePlatform.Modules.Mortgages.Application.SubmitMortgageApplication;
using MortgagePlatform.Modules.Mortgages.Infrastructure.Persistence;

namespace MortgagePlatform.Modules.Mortgages;

public static class MortgagesModule
{
    public static IServiceCollection AddMortgagesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Mortgages")
            ?? throw new InvalidOperationException(
                "Connection string 'Mortgages' is not configured.");

        services.AddDbContext<MortgagesDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<
            IMortgageApplicationRepository,
            MortgageApplicationRepository>();

        services.AddScoped<CreateMortgageApplicationHandler>();
        services.AddScoped<SubmitMortgageApplicationHandler>();

        return services;
    }
}