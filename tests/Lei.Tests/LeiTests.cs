using Lei;

namespace LeiTests;

public class LeiTests
{
    // Real, fully-conforming Legal Entity Identifiers from GLEIF public reference data.
    // Each has a 4-char LOU prefix, the reserved "00" at positions 5-6, and correct MOD 97-10 check digits.
    public static TheoryData<string> ValidLeis => new()
    {
        "529900T8BM49AURSDO55", // Deutsche Bank AG
        "213800WSGIIZCXF1P572",
        "5493001KJTIIGC8Y1R12",
        "254900OPPU84GM83MG36",
    };

    private const int PayloadLength = 18;
    private const int CheckDigitsLength = 2;

    [Theory]
    [MemberData(nameof(ValidLeis))]
    public void IsValid_returns_true_for_real_leis(string lei)
    {
        Assert.True(LeiValidator.IsValid(lei));
    }

    // The objective correctness oracle: recomputing the check digits from the first 18 characters
    // must reproduce the final 2 characters of every valid LEI.
    [Theory]
    [MemberData(nameof(ValidLeis))]
    public void ComputeCheckDigits_reproduces_the_last_two_characters(string lei)
    {
        var payload = lei[..PayloadLength];
        var expected = lei[PayloadLength..];

        Assert.Equal(expected, LeiValidator.ComputeCheckDigits(payload));
    }

    [Fact]
    public void ComputeCheckDigits_known_answer()
    {
        Assert.Equal("55", LeiValidator.ComputeCheckDigits("529900T8BM49AURSDO"));
    }

    [Fact]
    public void Validate_populates_structural_parts_on_success()
    {
        var result = LeiValidator.Validate("529900T8BM49AURSDO55");

        Assert.True(result.IsValid);
        Assert.Equal(LeiValidationError.None, result.Error);
        Assert.Equal("5299", result.LouPrefix);
        Assert.Equal("T8BM49AURSDO", result.EntityPart);
        Assert.Equal("55", result.CheckDigits);
    }

    [Theory]
    [InlineData("529900t8bm49aursdo55")] // lowercase, normalized to upper
    [InlineData("  529900T8BM49AURSDO55  ")] // surrounding whitespace, trimmed
    public void IsValid_normalizes_case_and_trims(string lei)
    {
        Assert.True(LeiValidator.IsValid(lei));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_reports_null_or_empty(string? lei)
    {
        var result = LeiValidator.Validate(lei);

        Assert.False(result.IsValid);
        Assert.Equal(LeiValidationError.NullOrEmpty, result.Error);
    }

    [Theory]
    [InlineData("529900T8BM49AURSDO5")] // 19 chars
    [InlineData("529900T8BM49AURSDO555")] // 21 chars
    public void Validate_reports_wrong_length(string lei)
    {
        var result = LeiValidator.Validate(lei);

        Assert.False(result.IsValid);
        Assert.Equal(LeiValidationError.WrongLength, result.Error);
    }

    [Theory]
    [InlineData("529900T8BM49AURSD@55")] // '@' is not allowed
    [InlineData("529900 8BM49AURSDO55")] // embedded space among 20 chars
    public void Validate_reports_invalid_character(string lei)
    {
        var result = LeiValidator.Validate(lei);

        Assert.False(result.IsValid);
        Assert.Equal(LeiValidationError.InvalidCharacter, result.Error);
    }

    [Theory]
    [InlineData("529910T8BM49AURSDO55")] // reserved position 5 is '1'
    [InlineData("7LTWFZYICNSX8D621K86")] // real legacy CICI, positions 5-6 are "FZ"
    public void Validate_reports_reserved_digits_not_zero(string lei)
    {
        var result = LeiValidator.Validate(lei);

        Assert.False(result.IsValid);
        Assert.Equal(LeiValidationError.ReservedDigitsNotZero, result.Error);
    }

    [Theory]
    [InlineData("529900T8BM49AURSDO56")] // last check digit flipped
    [InlineData("529900T8BM49AURSDO54")]
    [InlineData("213800WSGIIZCXF1P573")]
    public void Validate_reports_bad_check_digits(string lei)
    {
        var result = LeiValidator.Validate(lei);

        Assert.False(result.IsValid);
        Assert.Equal(LeiValidationError.BadCheckDigits, result.Error);
    }

    [Fact]
    public void Validate_failure_leaves_parts_empty()
    {
        var result = LeiValidator.Validate("529900T8BM49AURSDO56");

        Assert.False(result.IsValid);
        Assert.Equal(string.Empty, result.LouPrefix);
        Assert.Equal(string.Empty, result.EntityPart);
        Assert.Equal(string.Empty, result.CheckDigits);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("529900T8BM49AURSD")] // 17 chars
    [InlineData("529900T8BM49AURSDOO")] // 19 chars
    [InlineData("529900T8BM49AURSD@")] // disallowed character
    public void ComputeCheckDigits_rejects_bad_payloads(string payload)
    {
        Assert.Throws<ArgumentException>(() => LeiValidator.ComputeCheckDigits(payload));
    }

    [Fact]
    public void ComputeCheckDigits_output_is_two_digits()
    {
        foreach (var lei in new[] { "529900T8BM49AURSDO55", "254900OPPU84GM83MG36" })
        {
            var check = LeiValidator.ComputeCheckDigits(lei[..PayloadLength]);

            Assert.Equal(CheckDigitsLength, check.Length);
            Assert.All(check, c => Assert.InRange(c, '0', '9'));
        }
    }
}
