using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

public record struct Guarantor(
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
