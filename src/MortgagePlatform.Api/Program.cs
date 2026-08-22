using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;
using MortgagePlatform.Modules.Mortgages.Infrastructure.Persistence;
using MortgagePlatform.Api.Infrastructure.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("Mortgages");

builder.Services.AddDbContext<MortgagesDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IMortgageApplicationRepository, MortgageApplicationRepository>();
builder.Services.AddScoped<CreateMortgageApplicationHandler>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.MapPost(
    "/mortgage-applications",
    async (
        CreateMortgageApplicationCommand command,
        CreateMortgageApplicationHandler handler,
        CancellationToken cancellationToken) =>
    {
        var application = await handler.HandleAsync(
            command,
            cancellationToken);

        return Results.Created(
            $"/mortgage-applications/{application.Id}",
            new
            {
                application.Id,
                application.Status
            });
    });

app.Run();
