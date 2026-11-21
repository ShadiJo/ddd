using BuildingBlocks.Domain;
using LoanApplication.Domain.Enums;

namespace LoanApplication.Domain.ValueObjects;

public sealed record ConditionallyApprovedReason
{
    public string Reason { get; }
    public ConditionallyApprovedReasonType Type { get; }

    public ConditionallyApprovedReason(string reason, ConditionallyApprovedReasonType type)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Conditionally approved reason reason is required.");

        var trimmed = reason.Trim();

        if (trimmed.Length > 2000)
            throw new DomainException("Conditionally approved reason cannot exceed 2000 characters.");

        if(!Enum.IsDefined(type))    
            throw new DomainException("invalid Conditionally approved reason type");

        Reason = trimmed;
        Type = type;
    }
}