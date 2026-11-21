using BuildingBlocks.Domain;
using System.Text.RegularExpressions;

namespace LoanApplication.Domain.ValueObjects;

public sealed record PhoneNumber
{
    private static readonly Regex MobilePattern = new(@"^09\d{9}$", RegexOptions.Compiled);

    public string Value { get; }

    public PhoneNumber(string value)
    {
        var normalized = Normalize(value);

        if (!MobilePattern.IsMatch(normalized))
            throw new DomainException("Phone number is not a valid mobile number.");

        Value = normalized;
    }

    // Example: 0912***6789. Useful when showing a guarantor in lists or logs.
    public string Masked() => $"{Value[..4]}***{Value[^4..]}";

    public override string ToString() => Value;

    private static string Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var sb = new System.Text.StringBuilder(input.Length);

        foreach (var c in input)
        {
            switch (c)
            {
                case >= '0' and <= '9':
                    sb.Append(c);
                    break;
                case >= '\u06F0' and <= '\u06F9': // Persian digits
                    sb.Append((char)('0' + (c - '\u06F0')));
                    break;
                case >= '\u0660' and <= '\u0669': // Arabic-Indic digits
                    sb.Append((char)('0' + (c - '\u0660')));
                    break;
                case '+' when sb.Length == 0:
                    sb.Append(c);
                    break;
                case ' ' or '-' or '(' or ')':
                    break; // separators are ignored
                default:
                    sb.Append(c); // anything else stays, so validation fails
                    break;
            }
        }

        var s = sb.ToString();

        if (s.StartsWith("+98")) return "0" + s[3..];
        if (s.StartsWith("0098")) return "0" + s[4..];
        if (s.StartsWith("98") && s.Length == 12) return "0" + s[2..];
        if (s.StartsWith('9') && s.Length == 10) return "0" + s;

        return s;
    }
}