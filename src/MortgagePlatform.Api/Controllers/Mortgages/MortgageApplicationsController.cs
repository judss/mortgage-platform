using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;
using MortgagePlatform.Modules.Mortgages.Application.SubmitMortgageApplication;

namespace MortgagePlatform.Api.Controllers.Mortgages;

[ApiController]
[Route("mortgage-applications")]
public sealed class MortgageApplicationsController(
    CreateMortgageApplicationHandler createHandler,
    SubmitMortgageApplicationHandler submitHandler) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMortgageApplicationCommand command,
        CancellationToken cancellationToken)
    {
        var application = await createHandler.HandleAsync(
            command,
            cancellationToken);

        return Created(
            $"/mortgage-applications/{application.Id}",
            new
            {
                application.Id,
                application.Status
            });
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new SubmitMortgageApplicationCommand(id);

        var application = await submitHandler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new
        {
            application.Id,
            Status = application.Status.GetDisplayName(),
            application.SubmittedAt
        });
    }
}