namespace LoanApplication.Domain;

public sealed record LoanTerms(LoanAmount Amount, PaymentPeriod Period, InterestRate Rate);
