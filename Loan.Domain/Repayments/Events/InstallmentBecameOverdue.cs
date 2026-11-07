using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Events;

public sealed record InstallmentBecameOverdue(
    BorrowerId BorrowerId,
    LoanId LoanId,
    InstallmentId InstallmentId,
    Money Amount,
    Sequence Sequence,
    DueDate dueDate,
    DateTimeOffset OccurredAt
) : IDomainEvent;
