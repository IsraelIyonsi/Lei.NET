using System.Globalization;
using Lei.Internal;

namespace Lei;

/// <summary>
/// Validation, parsing, and check-digit computation for Legal Entity Identifiers (LEI, ISO 17442).
/// </summary>
/// <remarks>
/// An LEI is 20 characters: a 4-character Local Operating Unit (LOU) prefix, two reserved "0"
/// characters, a 12-character entity-specific part, and 2 ISO 7064 MOD 97-10 check digits.
/// All operations are culture-independent and allocation-light.
/// </remarks>
public static class LeiValidator
{
    /// <summary>
    /// Returns whether <paramref name="lei"/> is a well-formed, check-digit-correct LEI.
    /// Input is trimmed and upper-cased invariantly before checking; null or empty is rejected.
    /// </summary>
    /// <param name="lei">The candidate identifier.</param>
    /// <returns><see langword="true"/> if the value is a valid LEI; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? lei) => Validate(lei).IsValid;

    /// <summary>
    /// Validates <paramref name="lei"/> and returns a structured result. On success the LOU prefix,
    /// entity part, and check digits are populated; on failure the reason is reported in
    /// <see cref="LeiValidationResult.Error"/>. Input is trimmed and upper-cased invariantly.
    /// </summary>
    /// <param name="lei">The candidate identifier.</param>
    /// <returns>The validation outcome.</returns>
    public static LeiValidationResult Validate(string? lei)
    {
        if (string.IsNullOrWhiteSpace(lei))
        {
            return LeiValidationResult.Failure(LeiValidationError.NullOrEmpty);
        }

        var normalized = Normalize(lei);

        if (normalized.Length != Constants.LeiLength)
        {
            return LeiValidationResult.Failure(LeiValidationError.WrongLength);
        }

        if (!AllCharactersAllowed(normalized))
        {
            return LeiValidationResult.Failure(LeiValidationError.InvalidCharacter);
        }

        if (!ReservedCharactersAreZero(normalized))
        {
            return LeiValidationResult.Failure(LeiValidationError.ReservedDigitsNotZero);
        }

        if (Mod97(normalized) != Constants.ValidRemainder)
        {
            return LeiValidationResult.Failure(LeiValidationError.BadCheckDigits);
        }

        return LeiValidationResult.Success(
            normalized.Substring(0, Constants.LouPrefixLength),
            normalized.Substring(Constants.EntityPartStartIndex, Constants.EntityPartLength),
            normalized.Substring(Constants.CheckDigitsStartIndex, Constants.CheckDigitsLength));
    }

    /// <summary>
    /// Computes the 2 ISO 7064 MOD 97-10 check digits for any 18-character LEI payload.
    /// This is a pure check-digit calculation: it verifies the length and character set only, and
    /// deliberately does NOT enforce the reserved-"00" structure at positions 5-6, so it returns
    /// well-formed check digits for whatever 18 characters are passed. Input is trimmed and
    /// upper-cased invariantly.
    /// </summary>
    /// <param name="first18">The 18-character payload (LOU prefix, reserved digits, and entity part).</param>
    /// <returns>The 2 check digits, zero-padded (for example, "55").</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="first18"/> is null, empty, not 18 characters, or contains a disallowed character.
    /// </exception>
    public static string ComputeCheckDigits(string first18)
    {
        if (string.IsNullOrWhiteSpace(first18))
        {
            throw new ArgumentException("The payload must not be null or empty.", nameof(first18));
        }

        var normalized = Normalize(first18);

        if (normalized.Length != Constants.PayloadLength)
        {
            throw new ArgumentException(
                $"The payload must be exactly {Constants.PayloadLength} characters.", nameof(first18));
        }

        if (!AllCharactersAllowed(normalized))
        {
            throw new ArgumentException(
                "The payload must contain only digits 0-9 and uppercase letters A-Z.", nameof(first18));
        }

        var remainderWithTwoZeros = (Mod97(normalized) * Constants.LetterRadix) % Constants.Mod97Divisor;
        var checkValue = Constants.CheckDigitComplement - remainderWithTwoZeros;
        return checkValue.ToString(CultureInfo.InvariantCulture).PadLeft(Constants.CheckDigitsLength, '0');
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();

    private static bool AllCharactersAllowed(string value)
    {
        foreach (var c in value)
        {
            if (!IsAllowed(c))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsAllowed(char c) => IsDigit(c) || IsUpperLetter(c);

    private static bool IsDigit(char c) => c is >= '0' and <= '9';

    private static bool IsUpperLetter(char c) => c is >= 'A' and <= 'Z';

    private static bool ReservedCharactersAreZero(string value)
    {
        for (var i = Constants.ReservedStartIndex; i < Constants.ReservedStartIndex + Constants.ReservedLength; i++)
        {
            if (value[i] != Constants.ReservedChar)
            {
                return false;
            }
        }

        return true;
    }

    private static int Mod97(string value)
    {
        var remainder = 0;
        foreach (var c in value)
        {
            remainder = IsDigit(c)
                ? (remainder * Constants.DecimalRadix + (c - '0')) % Constants.Mod97Divisor
                : (remainder * Constants.LetterRadix + (c - 'A' + Constants.LetterValueOffset)) % Constants.Mod97Divisor;
        }

        return remainder;
    }
}
