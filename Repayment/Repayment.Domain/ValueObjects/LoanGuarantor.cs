using BuildingBlocks.Domain;

namespace Repayment.Domain.ValueObjects;

public sealed record LoanGuarantor(
    NationalCode NationalId,
    string FullName,
    PhoneNumber PhoneNumber,
    EmployeeId? EmployeeId = null
)
{
    public string FullName { get; } =
        !string.IsNullOrWhiteSpace(FullName)
            ? FullName
            : throw new DomainException("Guarantor name is required.");
}
