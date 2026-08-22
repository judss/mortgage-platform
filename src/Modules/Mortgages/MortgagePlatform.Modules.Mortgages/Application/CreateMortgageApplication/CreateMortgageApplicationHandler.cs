using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Domain;

namespace MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;

public sealed class CreateMortgageApplicationHandler
{
    private readonly IMortgageApplicationRepository _repository;

    public CreateMortgageApplicationHandler(
        IMortgageApplicationRepository repository)
    {
        _repository = repository;
    }

    public async Task<MortgageApplication> HandleAsync(
        CreateMortgageApplicationCommand command,
        CancellationToken cancellationToken = default)
    {
        var application = new MortgageApplication(
            command.CustomerId,
            command.PropertyId,
            command.RequestedLoanAmount,
            command.AssignedBrokerUserId);

        await _repository.AddAsync(application, cancellationToken);

        return application;
    }
}