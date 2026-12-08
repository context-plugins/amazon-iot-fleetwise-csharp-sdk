using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record MqttTopicConfig
{
    /// <summary>
    /// The ARN of the MQTT topic.
    /// </summary>
    [JsonPropertyName("mqttTopicArn")]
    public required string MqttTopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the role that grants Amazon Web Services IoT FleetWise permission to access and act on messages sent to the MQTT topic.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
