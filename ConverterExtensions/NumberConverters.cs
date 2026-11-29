using System;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace ConverterExtensions
{
    public static partial class NumberConverters
    {
        #region Public Methods

        /// <summary>
        /// Extracts the first decimal number from the string. Returns 0 if none is found or parsing fails.
        /// Uses the invariant culture if no provider is given.
        /// </summary>
        public static decimal ToDecimal(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            var result = input.ToNullableDecimal(
                style: style,
                provider: provider);

            return result ?? 0;
        }

        /// <summary>
        /// Extracts the first decimal number from the string. Returns 0 if none is found or parsing fails.
        /// Uses the invariant culture if no provider is given.
        /// </summary>
        public static double ToDouble(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            var result = input.ToNullableDouble(
                style: style,
                provider: provider);

            return result ?? 0;
        }

        /// <summary>
        /// Extracts the first integer (digits up to the first separator) from the string.
        /// Returns 0 if none is found or parsing fails.
        /// </summary>
        public static int ToInt(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            var result = input.ToNullableInt(
                style: style,
                provider: provider);

            return result ?? 0;
        }

        /// <summary>
        /// Extracts the first integer (digits up to the first separator) from the string.
        /// Returns 0 if none is found or parsing fails.
        /// </summary>
        public static long ToLong(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            var result = input.ToNullableLong(
                style: style,
                provider: provider);

            return result ?? 0;
        }

        /// <summary>
        /// Extracts the first decimal number from the string. Returns null if none is found or parsing fails.
        /// </summary>
        public static decimal? ToNullableDecimal(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            return GetNumber<decimal>(
                input: input,
                regex: GetDecimalRegex(),
                style: style,
                provider: provider);
        }

        /// <summary>
        /// Extracts the first decimal number from the string. Returns null if none is found or parsing fails.
        /// </summary>
        public static double? ToNullableDouble(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            return GetNumber<double>(
                input: input,
                regex: GetDecimalRegex(),
                style: style,
                provider: provider);
        }

        /// <summary>
        /// Extracts the first integer (digits up to the first separator) from the string.
        /// Returns null if none is found or parsing fails.
        /// </summary>
        public static int? ToNullableInt(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            return GetNumber<int>(
                input: input,
                regex: GetIntegerRegex(),
                style: style,
                provider: provider);
        }

        /// <summary>
        /// Extracts the first integer (digits up to the first separator) from the string.
        /// Returns null if none is found or parsing fails.
        /// </summary>
        public static long? ToNullableLong(this string input, NumberStyles style = NumberStyles.Number,
            IFormatProvider provider = default)
        {
            return GetNumber<long>(
                input: input,
                regex: GetIntegerRegex(),
                style: style,
                provider: provider);
        }

        #endregion Public Methods

        #region Private Methods

        // Any sequence of digits, commas and dots which ends with a digit, optionally signed.
        // The lookbehind prevents starts in the middle of such a sequence (avoids quadratic backtracking).
        [GeneratedRegex(@"(?:-|(?<![0-9,.]))[0-9,.]*[0-9]")]
        private static partial Regex GetDecimalRegex();

        [GeneratedRegex(@"-?[0-9]+")]
        private static partial Regex GetIntegerRegex();

        private static T? GetNumber<T>(string input, Regex regex, NumberStyles style, IFormatProvider provider)
            where T : struct, INumberBase<T>
        {
            var result = default(T?);

            provider ??= CultureInfo.InvariantCulture;

            if (!string.IsNullOrWhiteSpace(input))
            {
                var matches = regex.EnumerateMatches(input);

                if (matches.MoveNext())
                {
                    var match = matches.Current;

                    if (T.TryParse(
                        s: input.AsSpan(
                            start: match.Index,
                            length: match.Length),
                        style: style,
                        provider: provider,
                        result: out T number))
                    {
                        result = number;
                    }
                }
            }

            return result;
        }

        #endregion Private Methods
    }
}
