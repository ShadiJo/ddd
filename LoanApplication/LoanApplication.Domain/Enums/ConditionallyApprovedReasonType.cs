namespace LoanApplication.Domain.Enums;

public enum ConditionallyApprovedReasonType: byte
{
    PaymentPeriod = 1,
    Amount = 2,
    InterestRate = 3,
    Other = 4
}
