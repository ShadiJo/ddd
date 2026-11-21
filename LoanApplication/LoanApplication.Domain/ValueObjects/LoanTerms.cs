namespace LoanApplication.Domain.ValueObjects;

public sealed record LoanTerms(LoanAmount Amount, PaymentPeriod Period, InterestRate Rate);
