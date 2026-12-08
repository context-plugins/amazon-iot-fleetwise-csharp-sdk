using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record VehicleMiddleware
{
    /// <summary>
    /// The name of the vehicle middleware.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol name of the vehicle middleware.
    /// </summary>
    [JsonPropertyName("protocolName")]
    public string ProtocolName { get; } = "ROS_2";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
