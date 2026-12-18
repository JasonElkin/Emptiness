using System;
using Moq;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Our.Umbraco.Nothingness.Tests
{
    internal static class TestHelpers
    {
        /// <summary>
        /// Creates a published property type for the given editor alias and data type configuration,
        /// without depending on the constructors of Umbraco's concrete published model types.
        /// </summary>
        public static IPublishedPropertyType PropertyType(string editorAlias, object? configuration)
        {
            var dataType = new PublishedDataType(123, editorAlias, null, new Lazy<object?>(() => configuration));

            var propertyType = new Mock<IPublishedPropertyType>();
            propertyType.SetupGet(x => x.EditorAlias).Returns(editorAlias);
            propertyType.SetupGet(x => x.DataType).Returns(dataType);
            return propertyType.Object;
        }
    }
}
