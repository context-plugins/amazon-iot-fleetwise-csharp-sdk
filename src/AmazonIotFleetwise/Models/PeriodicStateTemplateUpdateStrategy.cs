using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record PeriodicStateTemplateUpdateStrategy
{
    [JsonPropertyName("stateTemplateUpdateRate")]
    public required TimePeriod StateTemplateUpdateRate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
