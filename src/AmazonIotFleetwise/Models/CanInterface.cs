using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record CanInterface
{
    /// <summary>
    /// The unique name of the interface.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the communication protocol for the interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolName")]
    public string? ProtocolName { get; init; }

    /// <summary>
    /// The version of the communication protocol for the interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolVersion")]
    public string? ProtocolVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
