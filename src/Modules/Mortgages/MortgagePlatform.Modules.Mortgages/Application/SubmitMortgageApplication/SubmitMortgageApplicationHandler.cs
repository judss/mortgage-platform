using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Domain;

namespace MortgagePlatform.Modules.Mortgages.Application.SubmitMortgageApplication;

public sealed class SubmitMortgageApplicationHandler
{
    private readonly IMortgageApplicationRepository _repository;

    public SubmitMortgageApplicationHandler(
        IMortgageApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<MortgageApplication> HandleAsync(
        SubmitMortgageApplicationCommand command,
        CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(
            command.MortgageApplicationId,
            cancellationToken) ?? throw new InvalidOperationException(
                $"Mortgage application with ID '{command.MortgageApplicationId}' not found.");

        application.Submit();

        await _repository.SaveChangesAsync(cancellationToken);

        return application;
    }
}