using System;
using System.Globalization;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;

namespace Our.Umbraco.Emptiness.PropertyValueConverters
{
    public class NullableLabelConverter : IPropertyValueConverter
    {
        readonly IPropertyValueConverter coreConverter = new LabelValueConverter();

        /// <summary>
        /// Gets the label's value type (one of <see cref="ValueTypes"/>).
        /// </summary>
        /// <remarks>
        /// Umbraco 19 replaced the single configurable label editor with one editor per value type,
        /// so the editor alias is checked first. String literals are used because the alias constants
        /// do not exist before Umbraco 19. Before Umbraco 19 (and for the plain "Umbraco.Label" editor)
        /// the value type comes from the data type's <see cref="LabelConfiguration"/>.
        /// </remarks>
        private static string? GetValueType(IPublishedPropertyType propertyType) => propertyType.EditorAlias switch
        {
            "Umbraco.Label.Integer" => ValueTypes.Integer,
            "Umbraco.Label.BigInt" => ValueTypes.Bigint,
            "Umbraco.Label.Decimal" => ValueTypes.Decimal,
            "Umbraco.Label.DateTime" => ValueTypes.DateTime,
            "Umbraco.Label.Time" => ValueTypes.Time,
            "Umbraco.Label.Text" => ValueTypes.Text,
#pragma warning disable CS0618 // LabelConfiguration is obsolete from Umbraco 19 but still the source of truth before it.
            _ => (propertyType.DataType.ConfigurationObject as LabelConfiguration)?.ValueType,
#pragma warning restore CS0618
        };

        public Type GetPropertyValueType(IPublishedPropertyType propertyType)
        {
            return GetValueType(propertyType) switch
            {
                ValueTypes.DateTime or ValueTypes.Date => typeof(DateTime?),
                ValueTypes.Time => typeof(TimeSpan?),
                ValueTypes.Decimal => typeof(decimal?),
                ValueTypes.Integer => typeof(int?),
                ValueTypes.Bigint => typeof(long?),
                _ => typeof(string),
            };
        }

        public object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview)
        {
            switch (GetValueType(propertyType))
            {
                case ValueTypes.DateTime:
                case ValueTypes.Date:
                    if (source is DateTime sourceDateTime)
                        return sourceDateTime;
                    if (source is string sourceDateTimeString)
                        return DateTime.TryParse(sourceDateTimeString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : null;
                    return null;
                case ValueTypes.Time:
                    if (source is DateTime sourceTime)
                        return sourceTime.TimeOfDay;
                    if (source is string sourceTimeString)
                        return TimeSpan.TryParse(sourceTimeString, CultureInfo.InvariantCulture, out var ts) ? ts : null;
                    return null;
                case ValueTypes.Decimal:
                    if (source is decimal sourceDecimal) return sourceDecimal;
                    if (source is string sourceDecimalString)
                        return decimal.TryParse(sourceDecimalString, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;
                    if (source is double sourceDouble)
                        return DecimalConversion.FromDouble(sourceDouble);
                    return null;
                case ValueTypes.Integer:
                    if (source is int sourceInt) return sourceInt;
                    if (source is long sourceIntAsLong && sourceIntAsLong is >= int.MinValue and <= int.MaxValue) return (int)sourceIntAsLong;
                    if (source is string sourceIntString)
                        return int.TryParse(sourceIntString, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) ? i : null;
                    return null;
                case ValueTypes.Bigint:
                    if (source is long sourceLong) return sourceLong;
                    if (source is int sourceLongAsInt) return (long)sourceLongAsInt;
                    if (source is string sourceLongString)
                        return long.TryParse(sourceLongString, out var i) ? i : null;
                    return null;
                default: // everything else is a string
                    return source?.ToString() ?? string.Empty;
            }
        }

        public bool IsConverter(IPublishedPropertyType propertyType)
            => coreConverter.IsConverter(propertyType);

        public bool? IsValue(object? value, PropertyValueLevel level)
            => coreConverter.IsValue(value, level);

        public PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType)
            => coreConverter.GetPropertyCacheLevel(propertyType);

        public object? ConvertIntermediateToObject(
            IPublishedElement owner,
            IPublishedPropertyType propertyType,
            PropertyCacheLevel referenceCacheLevel,
            object? inter,
            bool preview)
        {
            return coreConverter.ConvertIntermediateToObject(
                owner,
                propertyType,
                referenceCacheLevel,
                inter,
                preview);
        }
    }
}
