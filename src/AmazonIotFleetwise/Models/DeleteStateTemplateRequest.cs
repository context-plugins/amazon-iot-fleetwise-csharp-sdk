using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DeleteStateTemplateRequest
{
    /// <summary>
    /// The unique ID of the state template.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
