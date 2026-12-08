using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record ObdInterface
{
    /// <summary>
    /// The name of the interface.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the message requesting vehicle data.
    /// </summary>
    [JsonPropertyName("requestMessageId")]
    public required int RequestMessageId { get; init; }

    /// <summary>
    /// The standard OBD II PID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("obdStandard")]
    public string? ObdStandard { get; init; }

    /// <summary>
    /// The maximum number message requests per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pidRequestIntervalSeconds")]
    public int? PidRequestIntervalSeconds { get; init; }

    /// <summary>
    /// The maximum number message requests per diagnostic trouble code per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtcRequestIntervalSeconds")]
    public int? DtcRequestIntervalSeconds { get; init; }

    /// <summary>
    /// Whether to use extended IDs in the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useExtendedIds")]
    public string? UseExtendedIds { get; init; }

    /// <summary>
    /// Whether the vehicle has a transmission control module (TCM).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasTransmissionEcu")]
    public string? HasTransmissionEcu { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
