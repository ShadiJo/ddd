using Microsoft.EntityFrameworkCore;

namespace LoanApplication.Infrastructure.Data;

public class LoanApplicationDbContext : DbContext
{
    public DbSet<Domain.Entities.LoanApplication> LoanApplications { get; set; }
}
