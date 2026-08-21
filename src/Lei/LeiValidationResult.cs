namespace Lei;

/// <summary>
/// Why a candidate string is not a valid Legal Entity Identifier, or <see cref="None"/> when it is valid.
/// </summary>
public enum LeiValidationError
{
    /// <summary>The string is a valid LEI; no error.</summary>
    None = 0,

    /// <summary>The input was null, empty, or all whitespace (the field was not filled).</summary>
    NullOrEmpty,

    /// <summary>The string is not exactly 20 characters after trimming.</summary>
    WrongLength,

    /// <summary>The string contains a character outside the allowed set of digits 0-9 and uppercase A-Z.</summary>
    InvalidCharacter,

    /// <summary>The two reserved characters at positions 5 and 6 are not both "0".</summary>
    ReservedDigitsNotZero,

    /// <summary>The two trailing check digits fail the ISO 7064 MOD 97-10 test.</summary>
    BadCheckDigits,
}

/// <summary>
/// The outcome of validating a Legal Entity Identifier (ISO 17442). On success the structural
/// parts are populated; on failure <see cref="Error"/> explains why and the parts are empty.
/// </summary>
public sealed record LeiValidationResult
{
    private LeiValidationResult(
        bool isValid,
        LeiValidationError error,
        string louPrefix,
        string entityPart,
        string checkDigits)
    {
        IsValid = isValid;
        Error = error;
        LouPrefix = louPrefix;
        EntityPart = entityPart;
        CheckDigits = checkDigits;
    }

    /// <summary>Whether the candidate is a well-formed, check-digit-correct LEI.</summary>
    public bool IsValid { get; }

    /// <summary>The reason for failure, or <see cref="LeiValidationError.None"/> on success.</summary>
    public LeiValidationError Error { get; }

    /// <summary>The 4-character Local Operating Unit prefix (positions 1-4) on success; empty on failure.</summary>
    public string LouPrefix { get; }

    /// <summary>The 12-character entity-specific part (positions 7-18) on success; empty on failure.</summary>
    public string EntityPart { get; }

    /// <summary>The 2 check digits (positions 19-20) on success; empty on failure.</summary>
    public string CheckDigits { get; }

    internal static LeiValidationResult Failure(LeiValidationError error) =>
        new(false, error, string.Empty, string.Empty, string.Empty);

    internal static LeiValidationResult Success(string louPrefix, string entityPart, string checkDigits) =>
        new(true, LeiValidationError.None, louPrefix, entityPart, checkDigits);
}
