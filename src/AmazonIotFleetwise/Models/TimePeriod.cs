using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record TimePeriod
{
    /// <summary>
    /// A unit of time.
    /// </summary>
    [JsonPropertyName("unit")]
    public required Unit Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A number of time units.
    /// </summary>
    [JsonPropertyName("value")]
    public required int Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
