using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

public class Guarantor
{
    public NationalCode NationalId { get; private set; }
    public string FullName { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public EmployeeId? EmployeeId { get; private set; }

    private Guarantor() { } // EF Core constructor

    public Guarantor(
        NationalCode nationalId,
        string fullName,
        PhoneNumber phoneNumber,
        EmployeeId? employeeId = null
    )
    {
        NationalId = nationalId;
        FullName = !string.IsNullOrWhiteSpace(fullName)
            ? fullName
            : throw new DomainException("Guarantor name is required.");
        PhoneNumber = phoneNumber;
        EmployeeId = employeeId;
    }

    public override bool Equals(object? obj)
    {
        if (obj == null)
            return false;

        var other = obj as Guarantor;
        if (other == null)
            return false;

        return NationalId == other.NationalId;
    }
}
