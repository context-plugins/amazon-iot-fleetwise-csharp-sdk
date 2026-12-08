using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The network protocol for the vehicle. For example, CAN_SIGNAL specifies a protocol that defines how data is communicated between electronic control units (ECUs). OBD_SIGNAL specifies a protocol that defines how self-diagnostic data is communicated between ECUs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNetworkInterface>))]
public sealed class TypeNetworkInterface : OpenStringEnum<TypeNetworkInterface>
{
    private TypeNetworkInterface(string value) : base(value)
    {
    }

    public static readonly TypeNetworkInterface CanInterface = new("CAN_INTERFACE");

    public static readonly TypeNetworkInterface ObdInterface = new("OBD_INTERFACE");

    public static readonly TypeNetworkInterface VehicleMiddleware = new("VEHICLE_MIDDLEWARE");

    public static readonly TypeNetworkInterface CustomDecodingInterface = new("CUSTOM_DECODING_INTERFACE");

    public TResult Match<TResult>(Func<TResult> onCanInterface,
        Func<TResult> onObdInterface,
        Func<TResult> onVehicleMiddleware,
        Func<TResult> onCustomDecodingInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanInterface => onCanInterface(),
            _ when this == ObdInterface => onObdInterface(),
            _ when this == VehicleMiddleware => onVehicleMiddleware(),
            _ when this == CustomDecodingInterface => onCustomDecodingInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanInterface,
        Action onObdInterface,
        Action onVehicleMiddleware,
        Action onCustomDecodingInterface,
        Action<string> otherwise)
    {
        if (this == CanInterface) onCanInterface();
        else if (this == ObdInterface) onObdInterface();
        else if (this == VehicleMiddleware) onVehicleMiddleware();
        else if (this == CustomDecodingInterface) onCustomDecodingInterface();
        else otherwise(Value);
    }
}
