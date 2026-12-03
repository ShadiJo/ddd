using LoanApplication.Domain.Repositories;
using LoanApplication.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LoanApplication.Infrastructure.Data;

public class LoanApplicationRepository : ILoanApplicationRepository
{
    private readonly LoanApplicationDbContext _dbContext;

    public LoanApplicationRepository(LoanApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Domain.Entities.LoanApplication application, CancellationToken ct)
    {
        await _dbContext.LoanApplications.AddAsync(application, ct);
    }

    public async Task<Domain.Entities.LoanApplication> Get(
        LoanApplicationId id,
        CancellationToken ct
    )
    {
        return await _dbContext.LoanApplications.FirstOrDefaultAsync(p => p.Id == id, ct);
    }
}
