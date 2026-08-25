using MortgagePlatform.Api.Infrastructure.ExceptionHandling;

namespace MortgagePlatform.Api;

public static class ApiConfiguration
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services)
    {
        services.AddControllers();

        services.AddProblemDetails();

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddOpenApi();

        return services;
    }
}