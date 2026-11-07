namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanTerms(LoanAmount Amount, PaymentPeriod Period, InterestRate Rate);
