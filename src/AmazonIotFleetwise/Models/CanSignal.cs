using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record CanSignal
{
    /// <summary>
    /// The ID of the message.
    /// </summary>
    [JsonPropertyName("messageId")]
    public required int MessageId { get; init; }

    /// <summary>
    /// Whether the byte ordering of a CAN message is big-endian.
    /// </summary>
    [JsonPropertyName("isBigEndian")]
    public required string IsBigEndian
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Determines whether the message is signed (true) or not (false). If it's signed, the message can represent both positive and negative numbers. The isSigned parameter only applies to the INTEGER raw signal type, and it doesn't affect the FLOATING_POINT raw signal type.
    /// </summary>
    [JsonPropertyName("isSigned")]
    public required string IsSigned
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates the beginning of the CAN signal. This should always be the least significant bit (LSB). This value might be different from the value in a DBC file. For little endian signals, startBit is the same value as in the DBC file. For big endian signals in a DBC file, the start bit is the most significant bit (MSB). You will have to calculate the LSB instead and pass it as the startBit.
    /// </summary>
    [JsonPropertyName("startBit")]
    public required int StartBit { get; init; }

    /// <summary>
    /// The offset used to calculate the signal value. Combined with factor, the calculation is value = raw_value * factor + offset.
    /// </summary>
    [JsonPropertyName("offset")]
    public required double Offset { get; init; }

    /// <summary>
    /// A multiplier used to decode the CAN message.
    /// </summary>
    [JsonPropertyName("factor")]
    public required double Factor { get; init; }

    /// <summary>
    /// How many bytes of data are in the message.
    /// </summary>
    [JsonPropertyName("length")]
    public required int Length { get; init; }

    /// <summary>
    /// The name of the signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The value type of the signal. The default value is INTEGER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalValueType")]
    public SignalValueType? SignalValueType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
