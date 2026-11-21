namespace Repayment.Contracts
{
    public sealed record InstallmentBecameOverdueIntegrationEvent
        (Guid EventId, 
         Guid LoanId,
         Guid BorrowerId,
         DateOnly DueDate,
         int InstallmentNumber,
         DateTimeOffset OccurredAt
        );
}
