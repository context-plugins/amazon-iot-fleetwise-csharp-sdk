using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record ListFleetsForVehicleResponse
{
    /// <summary>
    /// A list of fleet IDs that the vehicle is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fleets")]
    public IReadOnlyList<string>? Fleets { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results, or null if there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListFleetsForVehicleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fleets.ValueEquals(other.Fleets)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fleets);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
