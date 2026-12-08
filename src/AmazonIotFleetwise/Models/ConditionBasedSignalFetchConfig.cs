using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record ConditionBasedSignalFetchConfig
{
    /// <summary>
    /// The condition that must be satisfied to trigger a signal fetch.
    /// </summary>
    [JsonPropertyName("conditionExpression")]
    public required string ConditionExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates the mode in which the signal fetch is triggered.
    /// </summary>
    [JsonPropertyName("triggerMode")]
    public required TriggerModeConditionBasedSignalFetchConfig TriggerMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
