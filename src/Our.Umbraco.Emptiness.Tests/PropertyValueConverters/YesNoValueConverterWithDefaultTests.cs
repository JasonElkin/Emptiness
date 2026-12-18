using NUnit.Framework;
using Our.Umbraco.Emptiness.PropertyValueConverters;
using System.Collections.Generic;

namespace Our.Umbraco.Nothingness.Tests.PropertyValueConverters
{
    [TestFixture]
    public class YesNoValueConverterWithDefaultTests
    {
        [TestCase(1, false, true)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, false)]
        [TestCase("", false, false)]
        [TestCase("", true, true)]
        [TestCase("1", false, true)]
        [TestCase("0", true, false)]
        [TestCase("true", false, true)]
        [TestCase("false", true, false)]
        [TestCase("TrUe", false, true)]
        [TestCase("FaLse", true, false)]
        [TestCase(null, false, false)]
        [TestCase(null, true, true)]
        public void WillConvertOrReturnDefaultConfigValue(object value, bool defaultValue, bool expected)
        {
            var publishedPropType = TestHelpers.PropertyType(
                "Umbraco.TrueFalse",
                new Dictionary<string, object> { ["default"] = defaultValue });

            var pvc = new YesNoDefaultConverter();

            var converted = pvc.ConvertSourceToIntermediate(null, publishedPropType, value, false);

            Assert.AreEqual(expected, converted);
        }

        [TestCase(null, false)]
        [TestCase("", false)]
        public void WillReturnFalseWhenNoDefaultIsConfigured(object value, bool expected)
        {
            var emptyConfig = TestHelpers.PropertyType("Umbraco.TrueFalse", new Dictionary<string, object>());
            var noConfig = TestHelpers.PropertyType("Umbraco.TrueFalse", null);

            var pvc = new YesNoDefaultConverter();

            Assert.AreEqual(expected, pvc.ConvertSourceToIntermediate(null!, emptyConfig, value, false));
            Assert.AreEqual(expected, pvc.ConvertSourceToIntermediate(null!, noConfig, value, false));
        }

        [TestCase("1", true)]
        [TestCase("true", true)]
        [TestCase("0", false)]
        public void WillReadDefaultStoredAsString(string defaultValue, bool expected)
        {
            var publishedPropType = TestHelpers.PropertyType(
                "Umbraco.TrueFalse",
                new Dictionary<string, object> { ["default"] = defaultValue });

            var pvc = new YesNoDefaultConverter();

            Assert.AreEqual(expected, pvc.ConvertSourceToIntermediate(null!, publishedPropType, null, false));
        }
    }
}
