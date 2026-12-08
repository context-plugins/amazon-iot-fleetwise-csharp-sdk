using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record InvalidNodeExceptionError
{
    /// <summary>
    /// The specified node type isn't valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalidNodes")]
    public IReadOnlyList<Node>? InvalidNodes { get; init; }

    /// <summary>
    /// The reason the node validation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvalidNodeExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvalidNodes.ValueEquals(other.InvalidNodes)
            && Reason.ValueEquals(other.Reason)
            && Message.ValueEquals(other.Message)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvalidNodes);
        hash.AddValue(Reason);
        hash.AddValue(Message);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
