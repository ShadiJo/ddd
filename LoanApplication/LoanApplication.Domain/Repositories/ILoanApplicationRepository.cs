using System;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Repositories;

public interface ILoanApplicationRepository
{
    Task<Entities.LoanApplication> Get(LoanApplicationId id, CancellationToken ct);
    Task Add(Entities.LoanApplication application, CancellationToken ct);
}
