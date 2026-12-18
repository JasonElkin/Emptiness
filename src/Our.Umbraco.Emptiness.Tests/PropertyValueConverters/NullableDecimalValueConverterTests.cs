using NUnit.Framework;
using Our.Umbraco.Emptiness.PropertyValueConverters;
using System.Globalization;
using Umbraco.Cms.Core.PropertyEditors;

namespace Our.Umbraco.Nothingness.Tests.PropertyValueConverters
{
    [TestFixture]
    public class NullableDecimalValueConverterTests
    {
        // Expected values are strings: decimals can't be attribute arguments, and from .NET 11
        // converting a double literal such as 1.65 to decimal is exact (1.6499999999999999111821580300).
        [TestCase("1", "1")]
        [TestCase("0", "0")]
        [TestCase("", null)]
        [TestCase(null, null)]
        [TestCase("-1", "-1")]
        [TestCase("1.65", "1.65")]
        [TestCase("-1.65", "-1.65")]
        [TestCase(1.65d, "1.65")]
        [TestCase(-1.65d, "-1.65")]
        [TestCase(0.1d, "0.1")]
        [TestCase(1e300d, null)]
        [TestCase(42, "42")]
        [TestCase(42L, "42")]
        public void WillConvertDecimalsOrNull(object value, string? expected)
        {
            var converter = new NullableDecimalConverter();
            var inter = converter.ConvertSourceToIntermediate(null, null, value, false);
            var result = converter.ConvertIntermediateToObject(null, null, PropertyCacheLevel.Unknown, inter, false);

            Assert.AreEqual(expected is null ? null : decimal.Parse(expected, CultureInfo.InvariantCulture), result);
        }
    }
}
