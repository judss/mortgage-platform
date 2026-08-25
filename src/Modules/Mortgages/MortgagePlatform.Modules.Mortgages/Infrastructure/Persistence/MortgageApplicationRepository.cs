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

    public async Task<MortgageApplication?> GetByIdAsync(Guid mortgageApplicationId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MortgageApplications.FindAsync(
        [mortgageApplicationId],
        cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}