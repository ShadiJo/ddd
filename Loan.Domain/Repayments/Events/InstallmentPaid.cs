using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Events;

public sealed record InstallmentPaid(
    LoanId id,
    BorrowerId borrowerId,
    Sequence sequence,
    DueDate dueDate,
    DateTimeOffset OccurredAt,
    object total1,
    object total
) : IDomainEvent;
