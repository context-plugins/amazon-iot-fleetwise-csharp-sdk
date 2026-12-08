using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record StructuredMessageFieldNameAndDataTypePair
{
    /// <summary>
    /// The field name of the structured message. It determines how a data value is referenced in the target language.
    /// </summary>
    [JsonPropertyName("fieldName")]
    public required string FieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required StructuredMessage DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
