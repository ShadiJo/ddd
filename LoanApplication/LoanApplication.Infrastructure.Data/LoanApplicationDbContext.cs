using BuildingBlocks.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LoanApplication.Infrastructure.Data;

public class LoanApplicationDbContext : DbContext
{
    // Each bounded context owns its own schema, so no context can read or write another
    // context's tables by accident. The outbox table lives here too: one outbox per context.
    public const string Schema = "loan_application";

    // The options (connection string, provider) are supplied by the host through dependency
    // injection, so this project never knows which database it runs against.
    public LoanApplicationDbContext(DbContextOptions<LoanApplicationDbContext> options)
        : base(options) { }

    public DbSet<Domain.Entities.LoanApplication> LoanApplications =>
        Set<Domain.Entities.LoanApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Without these two lines EF falls back to conventions: no value converters, no owned
        // types, no concurrency token and no outbox table.
        modelBuilder.ApplyConfiguration(new LoanApplicationConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
    }
}
