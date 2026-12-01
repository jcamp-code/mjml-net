namespace Mjml.Net.Types;

public sealed class IntegerType(bool allowPixels) : IType
{
    public bool Validate(string value, ref ValidationContext context)
    {
        var digits = allowPixels && value.EndsWith("px", StringComparison.Ordinal) ? value.AsSpan(0, value.Length - 2) : value.AsSpan();

        if (digits.IsEmpty)
        {
            return false;
        }

        foreach (var c in digits)
        {
            if (!char.IsAsciiDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    public string Coerce(string value)
    {
        var context = default(ValidationContext);

        // Like MJML, valid pixel values are rendered without the unit.
        if (allowPixels && value.EndsWith("px", StringComparison.Ordinal) && Validate(value, ref context))
        {
            return value[..^2];
        }

        return value;
    }
}
