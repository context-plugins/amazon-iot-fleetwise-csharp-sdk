using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record StructuredMessage
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primitiveMessageDefinition")]
    public PrimitiveMessageDefinition? PrimitiveMessageDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("structuredMessageListDefinition")]
    public StructuredMessageListDefinition? StructuredMessageListDefinition { get; init; }

    /// <summary>
    /// Represents a struct type node of the complex data structure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("structuredMessageDefinition")]
    public IReadOnlyList<StructuredMessageFieldNameAndDataTypePair>? StructuredMessageDefinition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StructuredMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimitiveMessageDefinition.ValueEquals(other.PrimitiveMessageDefinition)
            && StructuredMessageListDefinition.ValueEquals(other.StructuredMessageListDefinition)
            && StructuredMessageDefinition.ValueEquals(other.StructuredMessageDefinition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimitiveMessageDefinition);
        hash.AddValue(StructuredMessageListDefinition);
        hash.AddValue(StructuredMessageDefinition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
