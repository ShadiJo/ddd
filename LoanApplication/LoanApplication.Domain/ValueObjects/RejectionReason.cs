using BuildingBlocks.Domain;
using LoanApplication.Domain.Enums;

namespace LoanApplication.Domain.ValueObjects;

public sealed record RejectionReason
{
    public string Reason { get; }
    public RejectionReasonType Type { get; }

    public RejectionReason(string reason, RejectionReasonType type)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Rejection reason is required.");

        var trimmed = reason.Trim();

        if (trimmed.Length > 2000)
            throw new DomainException("Rejection reason cannot exceed 2000 characters.");

        if(!Enum.IsDefined(type))    
            throw new DomainException("invalid rejection reason type");

        Reason = trimmed;
        Type = type;
    }
}
