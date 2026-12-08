using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DeleteModelManifestRequest
{
    /// <summary>
    /// The name of the model manifest to delete.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
