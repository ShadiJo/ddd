namespace Loan.Domain.LoanApplications.ValueObjects;

public readonly record struct LoanApplicationId(Guid Id)
{
    public static LoanApplicationId New() => new LoanApplicationId(Guid.NewGuid());
}