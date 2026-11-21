namespace Repayment.Contracts
{
    public sealed record  LoanSettledEarlyIntegrationEvent(Guid EventId,
         Guid LoanId,
         Guid BorrowerId,
         DateOnly SettledOn,
         DateOnly FinalDueDate,
         DateTimeOffset OccurredAt
        );

}
