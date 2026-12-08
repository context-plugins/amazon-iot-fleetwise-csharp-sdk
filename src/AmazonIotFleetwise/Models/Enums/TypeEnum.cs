using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The network protocol for the vehicle. For example, CAN_SIGNAL specifies a protocol that defines how data is communicated between electronic control units (ECUs). OBD_SIGNAL specifies a protocol that defines how self-diagnostic data is communicated between ECUs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum CanSignal = new("CAN_SIGNAL");

    public static readonly TypeEnum ObdSignal = new("OBD_SIGNAL");

    public static readonly TypeEnum MessageSignal = new("MESSAGE_SIGNAL");

    public static readonly TypeEnum CustomDecodingSignal = new("CUSTOM_DECODING_SIGNAL");

    public TResult Match<TResult>(Func<TResult> onCanSignal,
        Func<TResult> onObdSignal,
        Func<TResult> onMessageSignal,
        Func<TResult> onCustomDecodingSignal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanSignal => onCanSignal(),
            _ when this == ObdSignal => onObdSignal(),
            _ when this == MessageSignal => onMessageSignal(),
            _ when this == CustomDecodingSignal => onCustomDecodingSignal(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanSignal,
        Action onObdSignal,
        Action onMessageSignal,
        Action onCustomDecodingSignal,
        Action<string> otherwise)
    {
        if (this == CanSignal) onCanSignal();
        else if (this == ObdSignal) onObdSignal();
        else if (this == MessageSignal) onMessageSignal();
        else if (this == CustomDecodingSignal) onCustomDecodingSignal();
        else otherwise(Value);
    }
}
