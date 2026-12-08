using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record StateTemplateUpdateStrategy
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("periodic")]
    public PeriodicStateTemplateUpdateStrategy? Periodic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onChange")]
    public IReadOnlyDictionary<string, JsonElement>? OnChange
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StateTemplateUpdateStrategy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Periodic.ValueEquals(other.Periodic)
            && OnChange.ValueEquals(other.OnChange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Periodic);
        hash.AddValue(OnChange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
