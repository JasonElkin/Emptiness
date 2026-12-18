using NUnit.Framework;
using Our.Umbraco.Emptiness.PropertyValueConverters;
using System;
using Umbraco.Cms.Core.PropertyEditors;

namespace Our.Umbraco.Nothingness.Tests.PropertyValueConverters
{
    [TestFixture]
    public class NullableLabelValueConverterTests
    {
        private static TestCaseData[] ValueTypeValues()
        {

            return new TestCaseData[]
            {
                new TestCaseData(ValueTypes.DateTime, new DateTime(2022, 3, 10), new DateTime(2022, 3, 10)),
                new TestCaseData(ValueTypes.DateTime, "2022-03-10", new DateTime(2022, 3, 10)),
                new TestCaseData(ValueTypes.DateTime, "", null),

                new TestCaseData(ValueTypes.Time, new DateTime(2022, 3, 10, 1, 2, 3), new TimeSpan(1,2,3)),
                new TestCaseData(ValueTypes.Time, "01:02:03", new TimeSpan(1,2,3)),
                new TestCaseData(ValueTypes.Time, "", null),

                new TestCaseData(ValueTypes.Decimal, "", null),
                new TestCaseData(ValueTypes.Decimal, 1m, 1m),
                new TestCaseData(ValueTypes.Decimal, "1", 1m),
                new TestCaseData(ValueTypes.Decimal, "0", 0m),
                new TestCaseData(ValueTypes.Decimal, "-1", -1m),
                new TestCaseData(ValueTypes.Decimal, "1.234", 1.234),
                new TestCaseData(ValueTypes.Decimal, "-1.234", -1.234),

                new TestCaseData(ValueTypes.Integer, "", null),
                new TestCaseData(ValueTypes.Integer, 1, 1),
                new TestCaseData(ValueTypes.Integer, "1", 1),
                new TestCaseData(ValueTypes.Integer, "0", 0),
                new TestCaseData(ValueTypes.Integer, "-1", -1),

                new TestCaseData(ValueTypes.Bigint, "", null),
                new TestCaseData(ValueTypes.Bigint, "1", 1f),
                new TestCaseData(ValueTypes.Bigint, "0", 0f),
                new TestCaseData(ValueTypes.Bigint, "-1", -1f),
                new TestCaseData(ValueTypes.Bigint, "-9223372036854775808", -9223372036854775808),

                new TestCaseData(ValueTypes.String, null, ""),
                new TestCaseData(ValueTypes.String, "", ""),
                new TestCaseData(ValueTypes.String, "Ahoy!", "Ahoy!"),

                new TestCaseData(ValueTypes.Json, "{json:true}", "{json:true}"),
                new TestCaseData(ValueTypes.Text, "That's no moon.", "That's no moon."),
                new TestCaseData(ValueTypes.Xml, "<xml><node>value</node></xml>", "<xml><node>value</node></xml>"),
            };
        }

        [Test, TestCaseSource("ValueTypeValues")]
        public void WillReturnCorrectlyConvertedValue(string type, object value, object expected)
        {
#pragma warning disable CS0618 // LabelConfiguration is obsolete from Umbraco 19, but still drives the plain "Umbraco.Label" editor.
            var publishedPropType = TestHelpers.PropertyType("Umbraco.Label", new LabelConfiguration { ValueType = type });
#pragma warning restore CS0618

            var converter = new NullableLabelConverter();

            var inter = converter.ConvertSourceToIntermediate(null, publishedPropType, value, false);
            var result = converter.ConvertIntermediateToObject(null, publishedPropType, PropertyCacheLevel.Unknown, inter, false);

            Assert.AreEqual(result, expected);
        }

        // Umbraco 19+ has one label editor per value type, with no LabelConfiguration.
        private static TestCaseData[] EditorAliasValues()
        {
            return new TestCaseData[]
            {
                new TestCaseData("Umbraco.Label.Integer", typeof(int?), "", null),
                new TestCaseData("Umbraco.Label.Integer", typeof(int?), "42", 42),
                new TestCaseData("Umbraco.Label.Integer", typeof(int?), 42L, 42),

                new TestCaseData("Umbraco.Label.BigInt", typeof(long?), "", null),
                new TestCaseData("Umbraco.Label.BigInt", typeof(long?), "9223372036854775807", long.MaxValue),
                new TestCaseData("Umbraco.Label.BigInt", typeof(long?), long.MaxValue, long.MaxValue),

                new TestCaseData("Umbraco.Label.Decimal", typeof(decimal?), "", null),
                new TestCaseData("Umbraco.Label.Decimal", typeof(decimal?), "1.5", 1.5m),

                new TestCaseData("Umbraco.Label.DateTime", typeof(DateTime?), "", null),
                new TestCaseData("Umbraco.Label.DateTime", typeof(DateTime?), "2022-03-10", new DateTime(2022, 3, 10)),

                new TestCaseData("Umbraco.Label.Time", typeof(TimeSpan?), "", null),
                new TestCaseData("Umbraco.Label.Time", typeof(TimeSpan?), "01:02:03", new TimeSpan(1, 2, 3)),

                new TestCaseData("Umbraco.Label.Text", typeof(string), null, ""),
                new TestCaseData("Umbraco.Label.Text", typeof(string), "Ahoy!", "Ahoy!"),

                // The plain label with no configuration holds a string.
                new TestCaseData("Umbraco.Label", typeof(string), "Ahoy!", "Ahoy!"),
            };
        }

        [Test, TestCaseSource("EditorAliasValues")]
        public void WillUseEditorAliasToDetermineValueType(string editorAlias, Type expectedType, object value, object expected)
        {
            var publishedPropType = TestHelpers.PropertyType(editorAlias, null);

            var converter = new NullableLabelConverter();

            Assert.AreEqual(expectedType, converter.GetPropertyValueType(publishedPropType));

            var inter = converter.ConvertSourceToIntermediate(null, publishedPropType, value, false);
            var result = converter.ConvertIntermediateToObject(null, publishedPropType, PropertyCacheLevel.Unknown, inter, false);

            Assert.AreEqual(expected, result);
        }
    }
}
