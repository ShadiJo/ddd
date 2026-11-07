namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanApplicationRules(
    Money MaxLoanAmount,
    int MinGuarantorCount,
    IReadOnlySet<int> AllowedPaymentPeriodsInMonths,
    TimeSpan ConditionalApprovalValidity);