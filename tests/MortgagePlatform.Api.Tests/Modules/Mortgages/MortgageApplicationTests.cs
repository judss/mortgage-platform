using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Application.CreateMortgageApplication;
using MortgagePlatform.Modules.Mortgages.Domain;
using MortgagePlatform.Modules.Mortgages.Domain.Events;

namespace MortgagePlatform.Api.Tests.Modules.Mortgages;

[TestFixture]
public class MortgageApplicationTests
{
    [Test]
    public void Constructor_WithValidDetails_CreatesDraftApplication()
    {
        // Arrange
        var customerId = Guid.CreateVersion7();
        var propertyId = Guid.CreateVersion7();
        var brokerId = Guid.CreateVersion7();

        // Act
        var application = new MortgageApplication(
            customerId,
            propertyId,
            500_000m,
            brokerId);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(application.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(application.CustomerId, Is.EqualTo(customerId));
            Assert.That(application.PropertyId, Is.EqualTo(propertyId));
            Assert.That(application.RequestedLoanAmount, Is.EqualTo(500_000m));
            Assert.That(application.AssignedBrokerUserId, Is.EqualTo(brokerId));
            Assert.That(application.Status, Is.EqualTo(MortgageApplicationStatus.Draft));
            Assert.That(application.SubmittedAt, Is.Null);
        });
    }

    [Test]
    public void Constructor_WithEmptyCustomerId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new MortgageApplication(
                Guid.Empty,
                Guid.CreateVersion7(),
                500_000m,
                Guid.CreateVersion7()));
    }

    [Test]
    public void Constructor_WithEmptyPropertyId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new MortgageApplication(
                Guid.CreateVersion7(),
                Guid.Empty,
                500_000m,
                Guid.CreateVersion7()));
    }

    [Test]
    public void Constructor_WithEmptyBrokerId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new MortgageApplication(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                500_000m,
                Guid.Empty));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-500000)]
    public void Constructor_WithInvalidLoanAmount_ThrowsArgumentOutOfRangeException(
        decimal requestedLoanAmount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new MortgageApplication(
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                requestedLoanAmount,
                Guid.CreateVersion7()));
    }

    [Test]
    public void Submit_WhenApplicationIsDraft_SetsStatusToSubmitted()
    {
        // Arrange
        var application = CreateValidApplication();

        // Act
        application.Submit();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(
                application.Status,
                Is.EqualTo(MortgageApplicationStatus.Submitted));

            Assert.That(application.SubmittedAt, Is.Not.Null);
        });
    }

    [Test]
    public void Submit_WhenApplicationIsAlreadySubmitted_ThrowsInvalidOperationException()
    {
        // Arrange
        var application = CreateValidApplication();
        application.Submit();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => application.Submit());

        // Assert
        Assert.That(
            exception!.Message,
            Is.EqualTo("Only draft applications can be submitted."));
    }

    [Test]
    public void Submit_WhenSuccessful_RaisesMortgageApplicationSubmittedEvent()
    {
        // Arrange
        var application = CreateValidApplication();

        // Act
        application.Submit();

        // Assert
        var domainEvent =
            application.DomainEvents
                .OfType<MortgageApplicationSubmitted>()
                .Single();

        Assert.Multiple(() =>
        {
            Assert.That(
                domainEvent.MortgageApplicationId,
                Is.EqualTo(application.Id));

            Assert.That(
                domainEvent.CustomerId,
                Is.EqualTo(application.CustomerId));

            Assert.That(
                domainEvent.SubmittedAt,
                Is.EqualTo(application.SubmittedAt));
        });
    }

    [Test]
    public async Task HandleAsync_WithValidCommand_CreatesAndPersistsDraftApplication()
    {
        var repository = new FakeMortgageApplicationRepository();

        var handler = new CreateMortgageApplicationHandler(repository);

        var command = new CreateMortgageApplicationCommand(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            500_000m,
            Guid.CreateVersion7());

        var result = await handler.HandleAsync(command);

        Assert.Multiple(() =>
        {
            Assert.That(result.Status, Is.EqualTo(MortgageApplicationStatus.Draft));
            Assert.That(repository.AddedApplication, Is.SameAs(result));
        });
    }

    private static MortgageApplication CreateValidApplication()
    {
        return new MortgageApplication(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            500_000m,
            Guid.CreateVersion7());
    }

    private sealed class FakeMortgageApplicationRepository
    : IMortgageApplicationRepository
    {
        private MortgageApplication? _seedApplication;
        public MortgageApplication? AddedApplication { get; private set; }
        public bool SaveChangesCalled { get; private set; }

        public void Seed(MortgageApplication application)
        {
            _seedApplication = application;
        }

        public Task AddAsync(
            MortgageApplication application,
            CancellationToken cancellationToken = default)
        {
            AddedApplication = application;
            return Task.CompletedTask;
        }

        public Task<MortgageApplication?> GetByIdAsync(
            Guid mortgageApplicationId,
            CancellationToken cancellationToken = default)
        {    
            return Task.FromResult(_seedApplication);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }
}