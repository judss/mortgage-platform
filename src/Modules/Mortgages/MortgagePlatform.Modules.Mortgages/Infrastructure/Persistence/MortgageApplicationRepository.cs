using MortgagePlatform.Modules.Mortgages.Application.Abstractions;
using MortgagePlatform.Modules.Mortgages.Domain;

namespace MortgagePlatform.Modules.Mortgages.Infrastructure.Persistence;

public sealed class MortgageApplicationRepository
    : IMortgageApplicationRepository
{
    private readonly MortgagesDbContext _dbContext;

    public MortgageApplicationRepository(MortgagesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        MortgageApplication application,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.MortgageApplications.AddAsync(
            application,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}