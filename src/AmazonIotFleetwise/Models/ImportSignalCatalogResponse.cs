using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record ImportSignalCatalogResponse
{
    /// <summary>
    /// The name of the imported signal catalog.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the imported signal catalog.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
