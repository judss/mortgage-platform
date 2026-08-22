using MortgagePlatform.Modules.Mortgages.Domain.Events;

namespace MortgagePlatform.Modules.Mortgages.Domain;

public sealed class MortgageApplication
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid PropertyId { get; private set; }
    public decimal RequestedLoanAmount { get; private set; }
    public MortgageApplicationStatus Status { get; private set; }
    public DateTimeOffset ApplicationStartedAt { get; private set; }
    public DateTimeOffset? SubmittedAt { get; private set; }
    public Guid AssignedBrokerUserId { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private MortgageApplication()
    {
    }

    public MortgageApplication(
        Guid customerId,
        Guid propertyId,
        decimal requestedLoanAmount,
        Guid assignedBrokerUserId)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));

        if (propertyId == Guid.Empty)
            throw new ArgumentException("Property ID cannot be empty.", nameof(propertyId));

        if (assignedBrokerUserId == Guid.Empty)
            throw new ArgumentException("Broker ID cannot be empty.", nameof(assignedBrokerUserId));

        if (requestedLoanAmount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(requestedLoanAmount),
                "Requested loan amount must be greater than zero.");

        Id = Guid.NewGuid();
        CustomerId = customerId;
        PropertyId = propertyId;
        RequestedLoanAmount = requestedLoanAmount;
        AssignedBrokerUserId = assignedBrokerUserId;

        Status = MortgageApplicationStatus.Draft;
        ApplicationStartedAt = DateTimeOffset.UtcNow;
    }

    public void Submit()
    {
        if (Status != MortgageApplicationStatus.Draft)
            throw new InvalidOperationException("Only draft applications can be submitted.");

        Status = MortgageApplicationStatus.Submitted;
        SubmittedAt = DateTimeOffset.UtcNow;

        _domainEvents.Add(
        new MortgageApplicationSubmitted(
            Id,
            CustomerId,
            SubmittedAt.Value));
    }
}