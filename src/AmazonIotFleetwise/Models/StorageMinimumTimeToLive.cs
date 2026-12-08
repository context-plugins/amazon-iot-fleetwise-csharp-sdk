using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record StorageMinimumTimeToLive
{
    /// <summary>
    /// The time increment type.
    /// </summary>
    [JsonPropertyName("unit")]
    public required UnitStorageMinimumTimeToLive Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum amount of time to store the data.
    /// </summary>
    [JsonPropertyName("value")]
    public required int Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
