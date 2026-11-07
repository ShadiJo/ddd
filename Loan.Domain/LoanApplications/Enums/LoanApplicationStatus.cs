namespace Loan.Domain.LoanApplications.ValueObjects;

public enum LoanApplicationStatus : byte
{
    Submitted = 1,
    Approved = 2,
    Rejected = 3,
    ConditionallyApproved = 4,
    DeclinedByBorrower = 5,
    Expired = 6
}
