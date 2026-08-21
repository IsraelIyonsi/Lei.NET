namespace Lei.Internal;

internal static class Constants
{
    public const int LeiLength = 20;
    public const int PayloadLength = 18;

    public const int LouPrefixLength = 4;
    public const int ReservedStartIndex = 4;
    public const int ReservedLength = 2;
    public const int EntityPartStartIndex = 6;
    public const int EntityPartLength = 12;
    public const int CheckDigitsStartIndex = 18;
    public const int CheckDigitsLength = 2;

    public const char ReservedChar = '0';

    public const int Mod97Divisor = 97;
    public const int ValidRemainder = 1;
    public const int CheckDigitComplement = 98;

    public const int DecimalRadix = 10;
    public const int LetterRadix = 100;
    public const int LetterValueOffset = 10;
}
