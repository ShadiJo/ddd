using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Events;

public sealed record LoanGranted(
    LoanId LoanId,
    Guid LoanApplicationId,
    InterestRate InterestRate,
    Money Amount,
    PaymentPeriod PaymentPeriod,
    DateTimeOffset OccurredAt
) : IDomainEvent;
