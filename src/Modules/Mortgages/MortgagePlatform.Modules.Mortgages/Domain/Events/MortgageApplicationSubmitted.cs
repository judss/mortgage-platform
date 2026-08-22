namespace MortgagePlatform.Modules.Mortgages.Domain.Events;

public sealed record MortgageApplicationSubmitted(
    Guid MortgageApplicationId,
    Guid CustomerId,
    DateTimeOffset SubmittedAt) : IDomainEvent;