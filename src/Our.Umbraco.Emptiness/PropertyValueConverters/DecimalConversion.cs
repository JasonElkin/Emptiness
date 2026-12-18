using System.Globalization;

namespace Our.Umbraco.Emptiness.PropertyValueConverters
{
    internal static class DecimalConversion
    {
        /// <summary>
        /// Converts a double to the decimal with the same shortest round-trippable representation, e.g. 1.65d => 1.65m.
        /// </summary>
        /// <remarks>
        /// Convert.ToDecimal(double) is exact from .NET 11 (1.65d => 1.6499999999999999111821580300m),
        /// whereas editors expect the value they entered. Returns null if the value is outside the range of decimal.
        /// </remarks>
        public static decimal? FromDouble(double value)
            => decimal.TryParse(
                value.ToString("R", CultureInfo.InvariantCulture),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var result)
                ? result
                : null;
    }
}
