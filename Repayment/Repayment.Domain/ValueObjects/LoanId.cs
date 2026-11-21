namespace Repayment.Domain.ValueObjects;

public readonly record struct LoanId(Guid Value)
{
    public static LoanId New() => new LoanId(Guid.CreateVersion7());
     
}
