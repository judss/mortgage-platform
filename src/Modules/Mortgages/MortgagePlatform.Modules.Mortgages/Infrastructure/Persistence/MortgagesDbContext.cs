using Microsoft.EntityFrameworkCore;
using MortgagePlatform.Modules.Mortgages.Domain;

namespace MortgagePlatform.Modules.Mortgages.Infrastructure.Persistence;

public sealed class MortgagesDbContext : DbContext
{
    public MortgagesDbContext(DbContextOptions<MortgagesDbContext> options)
        : base(options)
    {
    }

    public DbSet<MortgageApplication> MortgageApplications =>
        Set<MortgageApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var mortgage = modelBuilder.Entity<MortgageApplication>();

        mortgage.ToTable("MortgageApplications", "mortgages");

        mortgage.HasKey(x => x.Id);

        mortgage.Property(x => x.RequestedLoanAmount)
            .HasPrecision(18, 2);

        mortgage.Property(x => x.Status)
            .HasConversion<string>();

        mortgage.Ignore(x => x.DomainEvents);
    }
}