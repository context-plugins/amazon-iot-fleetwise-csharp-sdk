using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record GetVehicleRequest
{
    /// <summary>
    /// The ID of the vehicle to retrieve information about.
    /// </summary>
    [JsonPropertyName("vehicleName")]
    public required string VehicleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
