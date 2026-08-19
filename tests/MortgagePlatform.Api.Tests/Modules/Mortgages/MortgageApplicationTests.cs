using MortgagePlatform.Modules.Mortgages.Domain;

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

    private static MortgageApplication CreateValidApplication()
    {
        return new MortgageApplication(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            500_000m,
            Guid.CreateVersion7());
    }
}