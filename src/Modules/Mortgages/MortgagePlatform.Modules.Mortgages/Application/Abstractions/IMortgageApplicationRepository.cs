using MortgagePlatform.Modules.Mortgages.Domain;

namespace MortgagePlatform.Modules.Mortgages.Application.Abstractions;

public interface IMortgageApplicationRepository
{
    Task AddAsync(
        MortgageApplication application,
        CancellationToken cancellationToken = default);
}