using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record ObdSignal
{
    /// <summary>
    /// The length of the requested data.
    /// </summary>
    [JsonPropertyName("pidResponseLength")]
    public required int PidResponseLength { get; init; }

    /// <summary>
    /// The mode of operation (diagnostic service) in a message.
    /// </summary>
    [JsonPropertyName("serviceMode")]
    public required int ServiceMode { get; init; }

    /// <summary>
    /// The diagnostic code used to request data from a vehicle for this signal.
    /// </summary>
    [JsonPropertyName("pid")]
    public required int Pid { get; init; }

    /// <summary>
    /// A multiplier used to decode the message.
    /// </summary>
    [JsonPropertyName("scaling")]
    public required double Scaling { get; init; }

    /// <summary>
    /// The offset used to calculate the signal value. Combined with scaling, the calculation is value = raw_value * scaling + offset.
    /// </summary>
    [JsonPropertyName("offset")]
    public required double Offset { get; init; }

    /// <summary>
    /// Indicates the beginning of the message.
    /// </summary>
    [JsonPropertyName("startByte")]
    public required int StartByte { get; init; }

    /// <summary>
    /// The length of a message.
    /// </summary>
    [JsonPropertyName("byteLength")]
    public required int ByteLength { get; init; }

    /// <summary>
    /// The number of positions to shift bits in the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bitRightShift")]
    public int? BitRightShift { get; init; }

    /// <summary>
    /// The number of bits to mask in a message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bitMaskLength")]
    public int? BitMaskLength { get; init; }

    /// <summary>
    /// Determines whether the message is signed (true) or not (false). If it's signed, the message can represent both positive and negative numbers. The isSigned parameter only applies to the INTEGER raw signal type, and it doesn't affect the FLOATING_POINT raw signal type. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSigned")]
    public string? IsSigned { get; init; }

    /// <summary>
    /// The value type of the signal. The default value is INTEGER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalValueType")]
    public SignalValueType? SignalValueType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
