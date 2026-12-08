using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DataPartitionStorageOptions
{
    [JsonPropertyName("maximumSize")]
    public required StorageMaximumSize MaximumSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The folder name for the data partition under the campaign storage folder.
    /// </summary>
    [JsonPropertyName("storageLocation")]
    public required string StorageLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("minimumTimeToLive")]
    public required StorageMinimumTimeToLive MinimumTimeToLive
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
