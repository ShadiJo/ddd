namespace Loan.Domain.Repayments.ValueObjects;

public readonly record struct InstallmentId(Guid Value)
{
    public static InstallmentId New() => new InstallmentId(Guid.CreateVersion7());
}
