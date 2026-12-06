using Tyke.Net;

namespace UnitTests;

public class ExtensionsTests
{
    [Theory]
    [InlineData((byte)'a', (byte)'A')]
    [InlineData((byte)'z', (byte)'Z')]
    [InlineData((byte)'A', (byte)'A')]
    [InlineData((byte)'Z', (byte)'Z')]
    [InlineData((byte)'0', (byte)'0')]
    [InlineData((byte)' ', (byte)' ')]
    public void ToUpperInvariant_ReturnsExpectedValue(byte input, byte expected)
    {
        Assert.Equal(expected, input.ToUpperInvariant());
    }

    [Theory]
    [InlineData((byte)'0')]
    [InlineData((byte)'5')]
    [InlineData((byte)'9')]
    public void IsDigit_ReturnsTrue_ForDigits(byte value)
    {
        Assert.True(value.IsDigit());
    }

    [Theory]
    [InlineData((byte)'a')]
    [InlineData((byte)'Z')]
    [InlineData((byte)' ')]
    [InlineData((byte)'-')]
    [InlineData((byte)'/')]
    public void IsDigit_ReturnsFalse_ForNonDigits(byte value)
    {
        Assert.False(value.IsDigit());
    }

    [Theory]
    [InlineData((byte)'a')]
    [InlineData((byte)'z')]
    [InlineData((byte)'A')]
    [InlineData((byte)'Z')]
    public void IsLetter_ReturnsTrue_ForLetters(byte value)
    {
        Assert.True(value.IsLetter());
    }

    [Theory]
    [InlineData((byte)'0')]
    [InlineData((byte)'9')]
    [InlineData((byte)' ')]
    [InlineData((byte)'-')]
    [InlineData((byte)'/')]
    public void IsLetter_ReturnsFalse_ForNonLetters(byte value)
    {
        Assert.False(value.IsLetter());
    }

    [Fact]
    public void IsSpace_ReturnsTrue_ForSpace()
    {
        Assert.True(((byte)' ').IsSpace());
    }

    [Theory]
    [InlineData((byte)'A')]
    [InlineData((byte)'0')]
    [InlineData((byte)'\t')]
    [InlineData((byte)'\r')]
    [InlineData((byte)'\n')]
    public void IsSpace_ReturnsFalse_ForNonSpace(byte value)
    {
        Assert.False(value.IsSpace());
    }

    [Fact]
    public void IsSpaces_ReturnsTrue_ForAllSpaces()
    {
        var span = "        "u8;

        Assert.True(span.IsSpaces());
    }

    [Fact]
    public void IsSpaces_ReturnsFalse_WhenContainsLetter()
    {
        var span = "ABC DEF "u8;

        Assert.False(span.IsSpaces());
    }

    [Fact]
    public void IsSpaces_ReturnsFalse_WhenContainsDigit()
    {
        var span = "   123  "u8;

        Assert.False(span.IsSpaces());
    }

    [Fact]
    public void IsSpaces_ReturnsTrue_ForEmptySpan()
    {
        var span = ReadOnlySpan<byte>.Empty;

        Assert.True(span.IsSpaces());
    }

    [Fact]
    public void ToUpperInvariant_ConvertsEntireAlphabet()
    {
        for (var b = (byte)'a'; b <= (byte)'z'; b++)
        {
            Assert.Equal((byte)(b - 32), b.ToUpperInvariant());
        }
    }
}