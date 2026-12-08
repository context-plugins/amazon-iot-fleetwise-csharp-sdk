using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record CloudWatchLogDeliveryOptions
{
    /// <summary>
    /// The type of log to send data to Amazon CloudWatch Logs.
    /// </summary>
    [JsonPropertyName("logType")]
    public required LogType LogType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon CloudWatch Logs group the operation sends data to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
