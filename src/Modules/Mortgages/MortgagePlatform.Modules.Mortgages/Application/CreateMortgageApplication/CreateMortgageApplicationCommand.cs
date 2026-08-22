namespace MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;

public sealed record CreateMortgageApplicationCommand(
    Guid CustomerId,
    Guid PropertyId,
    decimal RequestedLoanAmount,
    Guid AssignedBrokerUserId);