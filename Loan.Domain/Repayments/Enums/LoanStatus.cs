namespace Loan.Domain.Repayments.Enums;

public enum LoanStatus : byte
{
    Active = 1,
    Settled = 2,
    SettledEarly = 3,
}


public enum PaymentMethod : byte
{
    Online = 1,
    InBank = 2
}