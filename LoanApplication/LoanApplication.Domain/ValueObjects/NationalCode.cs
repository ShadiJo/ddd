using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

public sealed record NationalCode
{
    public string Value { get; }

    public NationalCode(string value)
    {
        if (!IsValid(value))
            throw new DomainException("National code is not valid.");
        Value = value;
    }

    private static bool IsValid(string? v)
    {
        if (v is null || v.Length != 10 || !v.All(char.IsDigit))
            return false;
        if (v.Distinct().Count() == 1)
            return false;

        var sum = 0;
        for (var i = 0; i < 9; i++)
            sum += (v[i] - '0') * (10 - i);
        var r = sum % 11;
        var check = v[9] - '0';
        return r < 2 ? check == r : check == 11 - r;
    }
}
