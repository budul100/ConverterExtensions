using System.Globalization;
using ConverterExtensions;
using Xunit;

namespace ConverterExtensionsTests;

public class ConverterTests
{
    #region Public Methods

    [Fact]
    public void Convert_DefaultInt_ReturnsZero()
    {
        var result = default(int).Convert<int, int>();

        Assert.Equal(0, result);
    }

    [Fact]
    public void Convert_NullStringToInt_ReturnsZero()
    {
        var result = default(string).Convert<string, int>();

        Assert.Equal(0, result);
    }

    [Fact]
    public void Convert_NullStringToString_ReturnsNull()
    {
        var result = default(string).Convert<string, string>();

        Assert.Null(result);
    }

    [Fact]
    public void Convert_StringToDoubleWithGermanCurrentCulture_UsesInvariantCulture()
    {
        var current = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

            var result = "1.5".Convert<string, double>();

            Assert.Equal(1.5, result);
        }
        finally
        {
            CultureInfo.CurrentCulture = current;
        }
    }

    [Fact]
    public void Convert_StringToNullableInt_ReturnsValue()
    {
        var result = "5".Convert<string, int?>();

        Assert.Equal(5, result);
    }

    [Fact]
    public void Convert_WhitespaceStringToInt_ReturnsZero()
    {
        var result = "   ".Convert<string, int>();

        Assert.Equal(0, result);
    }

    [Fact]
    public void Convert_ZeroIntToString_ReturnsZeroText()
    {
        var result = 0.Convert<int, string>();

        Assert.Equal("0", result);
    }

    [Fact]
    public void ToDecimal_WithoutProvider_UsesInvariantCulture()
    {
        var result = "1,234.5".ToDecimal();

        Assert.Equal(1234.5m, result);
    }

    [Theory]
    [InlineData("AAa-9.999,99bb", "de-DE", -9999.99)]
    [InlineData("AAa-9,999.99bb", "en-GB", -9999.99)]
    [InlineData("AAa9.999,99bb", "de-DE", 9999.99)]
    [InlineData("AAa9,999.99bb", "en-GB", 9999.99)]
    public void ToDouble_MessyStringWithCulture_ReturnsNumber(string input, string culture, double expected)
    {
        var result = input.ToDouble(provider: CultureInfo.GetCultureInfo(culture));

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("second", TestEnum.Second)]
    [InlineData("FIRST", TestEnum.First)]
    [InlineData("unknown", TestEnum.None)]
    [InlineData(null, TestEnum.None)]
    public void ToEnum_Name_ReturnsMatchingValueOrNone(string input, TestEnum expected)
    {
        var result = input.ToEnum<TestEnum>();

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("AAa-9999,99bb", "de-DE", -9999)]
    [InlineData("AAa-9999.99bb", "en-GB", -9999)]
    [InlineData("AAa9999,99bb", "de-DE", 9999)]
    [InlineData("AAa9999.99bb", "en-GB", 9999)]
    public void ToInt_MessyStringWithCulture_ReturnsInteger(string input, string culture, int expected)
    {
        var result = input.ToInt(provider: CultureInfo.GetCultureInfo(culture));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToInt_Overflow_ReturnsZero()
    {
        var result = "99999999999".ToInt();

        Assert.Equal(0, result);
    }

    [Fact]
    public void ToLong_BeyondIntRange_ReturnsValue()
    {
        var result = "99999999999".ToLong();

        Assert.Equal(99999999999L, result);
    }

    [Fact]
    public void ToNullableInt_NonAsciiDigits_ReturnsNull()
    {
        var result = "٣".ToNullableInt();

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    public void ToNullableInt_NoNumber_ReturnsNull(string input)
    {
        var result = input.ToNullableInt();

        Assert.Null(result);
    }

    #endregion Public Methods
}
