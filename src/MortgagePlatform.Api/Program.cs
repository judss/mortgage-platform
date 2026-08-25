using MortgagePlatform.Api;
using MortgagePlatform.Modules.Documents;
using MortgagePlatform.Modules.Mortgages;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiServices()
    .AddMortgagesModule(builder.Configuration)
    .AddDocumentsModule(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();