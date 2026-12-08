using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record Ros2PrimitiveMessageDefinition
{
    /// <summary>
    /// The primitive type (integer, floating point, boolean, etc.) for the ROS 2 primitive message definition.
    /// </summary>
    [JsonPropertyName("primitiveType")]
    public required PrimitiveType PrimitiveType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The offset used to calculate the signal value. Combined with scaling, the calculation is value = raw_value * scaling + offset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public double? Offset { get; init; }

    /// <summary>
    /// A multiplier used to decode the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaling")]
    public double? Scaling { get; init; }

    /// <summary>
    /// An optional attribute specifying the upper bound for STRING and WSTRING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upperBound")]
    public int? UpperBound { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
