using System;
using System.Globalization;

namespace ConverterExtensions
{
    public static class CommonConverters
    {
        #region Public Methods

        /// <summary>
        /// Converts the input to the type <typeparamref name="U"/>. Returns the default value of
        /// <typeparamref name="U"/> if the input is null or a blank string. Uses the invariant culture.
        /// </summary>
        public static U Convert<T, U>(this T input)
            where T : IConvertible
        {
            var result = default(U);

            if (input is not null)
            {
                if (typeof(U) == typeof(T))
                {
                    result = (U)(object)input;
                }
                else if (input is not string text
                    || !string.IsNullOrWhiteSpace(text))
                {
                    var type = Nullable.GetUnderlyingType(typeof(U)) ?? typeof(U);

                    result = (U)System.Convert.ChangeType(
                        value: input,
                        conversionType: type,
                        provider: CultureInfo.InvariantCulture);
                }
            }

            return result;
        }

        /// <summary>
        /// Parses the string case-insensitively to the enum <typeparamref name="T"/>.
        /// Returns the default value of <typeparamref name="T"/> if the string cannot be parsed.
        /// </summary>
        public static T ToEnum<T>(this string value)
            where T : struct, Enum
        {
            Enum.TryParse(
                value: value,
                ignoreCase: true,
                result: out T result);

            return result;
        }

        #endregion Public Methods
    }
}
