using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record NetworkInterface
{
    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonPropertyName("interfaceId")]
    public required string InterfaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network protocol for the vehicle. For example, CAN_SIGNAL specifies a protocol that defines how data is communicated between electronic control units (ECUs). OBD_SIGNAL specifies a protocol that defines how self-diagnostic data is communicated between ECUs.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeNetworkInterface Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canInterface")]
    public CanInterface? CanInterface { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("obdInterface")]
    public ObdInterface? ObdInterface { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vehicleMiddleware")]
    public VehicleMiddleware? VehicleMiddleware { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customDecodingInterface")]
    public CustomDecodingInterface? CustomDecodingInterface { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
