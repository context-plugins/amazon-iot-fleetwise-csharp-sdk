using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DisassociateVehicleFleetRequest
{
    /// <summary>
    /// The unique ID of the vehicle to disassociate from the fleet.
    /// </summary>
    [JsonPropertyName("vehicleName")]
    public required string VehicleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of a fleet.
    /// </summary>
    [JsonPropertyName("fleetId")]
    public required string FleetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
