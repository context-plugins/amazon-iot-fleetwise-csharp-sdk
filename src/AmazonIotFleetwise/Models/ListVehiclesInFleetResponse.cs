using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record ListVehiclesInFleetResponse
{
    /// <summary>
    /// A list of vehicles associated with the fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vehicles")]
    public IReadOnlyList<string>? Vehicles { get; init; }

    /// <summary>
    /// The token to retrieve the next set of results, or null if there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListVehiclesInFleetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Vehicles.ValueEquals(other.Vehicles)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Vehicles);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
