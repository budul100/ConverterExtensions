using System.Globalization;
using ConverterExtensions;
using Xunit;

namespace ConverterExtensionsTests
{
    public class Tests
    {
        #region Public Methods

        [Fact]
        public void ConvertEmptyIntToInt()
        {
            var result = default(int).Convert<int, int>();

            Assert.Equal(0, result);
        }

        [Fact]
        public void ConvertEmptyStringToInt()
        {
            var result = default(string).Convert<string, int>();

            Assert.Equal(0, result);
        }

        [Fact]
        public void ConvertEmptyStringToString()
        {
            var result = default(string).Convert<string, string>();

            Assert.Null(result);
        }

        [Fact]
        public void ConvertStringToNullableInt()
        {
            var result = "5".Convert<string, int?>();

            Assert.Equal(5, result);
        }

        [Fact]
        public void ConvertStringToDoubleUsesInvariantCulture()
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
        public void ConvertWhitespaceStringToInt()
        {
            var result = "   ".Convert<string, int>();

            Assert.Equal(0, result);
        }

        [Fact]
        public void ConvertZeroIntToString()
        {
            var result = 0.Convert<int, string>();

            Assert.Equal("0", result);
        }

        [Theory]
        [InlineData("AAa-9.999,99bb", "de-DE", -9999.99)]
        [InlineData("AAa-9,999.99bb", "en-GB", -9999.99)]
        [InlineData("AAa9.999,99bb", "de-DE", 9999.99)]
        [InlineData("AAa9,999.99bb", "en-GB", 9999.99)]
        public void ConvertToDouble(string input, string culture, double expected)
        {
            var result = input.ToDouble(provider: CultureInfo.GetCultureInfo(culture));

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("AAa-9999,99bb", "de-DE", -9999)]
        [InlineData("AAa-9999.99bb", "en-GB", -9999)]
        [InlineData("AAa9999,99bb", "de-DE", 9999)]
        [InlineData("AAa9999.99bb", "en-GB", 9999)]
        public void ConvertToInt(string input, string culture, int expected)
        {
            var result = input.ToInt(provider: CultureInfo.GetCultureInfo(culture));

            Assert.Equal(expected, result);
        }

        [Fact]
        public void ConvertToDecimalDefaultsToInvariantCulture()
        {
            var result = "1,234.5".ToDecimal();

            Assert.Equal(1234.5m, result);
        }

        [Fact]
        public void ConvertToLongBeyondIntRange()
        {
            var result = "99999999999".ToLong();

            Assert.Equal(99999999999L, result);
        }

        [Fact]
        public void ConvertToIntOverflowReturnsZero()
        {
            var result = "99999999999".ToInt();

            Assert.Equal(0, result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("abc")]
        public void ConvertNoNumberToNullableInt(string input)
        {
            var result = input.ToNullableInt();

            Assert.Null(result);
        }

        [Fact]
        public void ConvertNonAsciiDigitsToNullableInt()
        {
            var result = "٣".ToNullableInt();

            Assert.Null(result);
        }

        [Theory]
        [InlineData("second", TestEnum.Second)]
        [InlineData("FIRST", TestEnum.First)]
        [InlineData("unknown", TestEnum.None)]
        [InlineData(null, TestEnum.None)]
        public void ConvertToEnum(string input, TestEnum expected)
        {
            var result = input.ToEnum<TestEnum>();

            Assert.Equal(expected, result);
        }

        #endregion Public Methods
    }
}
