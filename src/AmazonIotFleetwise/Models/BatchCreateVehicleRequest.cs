using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record BatchCreateVehicleRequest
{
    /// <summary>
    /// A list of information about each vehicle to create. For more information, see the API data type.
    /// </summary>
    [JsonPropertyName("vehicles")]
    public required IReadOnlyList<CreateVehicleRequestItem> Vehicles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchCreateVehicleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Vehicles.ValueEquals(other.Vehicles)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Vehicles);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
