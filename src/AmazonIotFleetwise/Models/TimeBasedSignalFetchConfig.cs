using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record TimeBasedSignalFetchConfig
{
    /// <summary>
    /// The frequency with which the signal fetch will be executed.
    /// </summary>
    [JsonPropertyName("executionFrequencyMs")]
    public required int ExecutionFrequencyMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
