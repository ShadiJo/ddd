using BuildingBlocks.Domain;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Events;

public sealed record InstallmentBecameOverdue(
    BorrowerId BorrowerId,
    LoanId LoanId,
    InstallmentId InstallmentId,
    Money Amount,
    Sequence Sequence,
    DueDate dueDate,
    DateTimeOffset OccurredAt
) : IDomainEvent;
