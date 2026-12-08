using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record StorageMaximumSize
{
    /// <summary>
    /// The data type of the data to store.
    /// </summary>
    [JsonPropertyName("unit")]
    public required UnitStorageMaximumSize Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum amount of time to store data.
    /// </summary>
    [JsonPropertyName("value")]
    public required int Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
