using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// A message about why the interface isn't valid.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonInvalidNetworkInterface>))]
public sealed class ReasonInvalidNetworkInterface : OpenStringEnum<ReasonInvalidNetworkInterface>
{
    private ReasonInvalidNetworkInterface(string value) : base(value)
    {
    }

    public static readonly ReasonInvalidNetworkInterface DuplicateNetworkInterface = new("DUPLICATE_NETWORK_INTERFACE");

    public static readonly ReasonInvalidNetworkInterface ConflictingNetworkInterface = new(
        "CONFLICTING_NETWORK_INTERFACE");

    public static readonly ReasonInvalidNetworkInterface NetworkInterfaceToAddAlreadyExists = new(
        "NETWORK_INTERFACE_TO_ADD_ALREADY_EXISTS");

    public static readonly ReasonInvalidNetworkInterface CanNetworkInterfaceInfoIsNull = new(
        "CAN_NETWORK_INTERFACE_INFO_IS_NULL");

    public static readonly ReasonInvalidNetworkInterface ObdNetworkInterfaceInfoIsNull = new(
        "OBD_NETWORK_INTERFACE_INFO_IS_NULL");

    public static readonly ReasonInvalidNetworkInterface NetworkInterfaceToRemoveAssociatedWithSignals = new(
        "NETWORK_INTERFACE_TO_REMOVE_ASSOCIATED_WITH_SIGNALS");

    public static readonly ReasonInvalidNetworkInterface VehicleMiddlewareNetworkInterfaceInfoIsNull = new(
        "VEHICLE_MIDDLEWARE_NETWORK_INTERFACE_INFO_IS_NULL");

    public static readonly ReasonInvalidNetworkInterface CustomDecodingSignalNetworkInterfaceInfoIsNull = new(
        "CUSTOM_DECODING_SIGNAL_NETWORK_INTERFACE_INFO_IS_NULL");

    public TResult Match<TResult>(Func<TResult> onDuplicateNetworkInterface,
        Func<TResult> onConflictingNetworkInterface,
        Func<TResult> onNetworkInterfaceToAddAlreadyExists,
        Func<TResult> onCanNetworkInterfaceInfoIsNull,
        Func<TResult> onObdNetworkInterfaceInfoIsNull,
        Func<TResult> onNetworkInterfaceToRemoveAssociatedWithSignals,
        Func<TResult> onVehicleMiddlewareNetworkInterfaceInfoIsNull,
        Func<TResult> onCustomDecodingSignalNetworkInterfaceInfoIsNull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DuplicateNetworkInterface => onDuplicateNetworkInterface(),
            _ when this == ConflictingNetworkInterface => onConflictingNetworkInterface(),
            _ when this == NetworkInterfaceToAddAlreadyExists => onNetworkInterfaceToAddAlreadyExists(),
            _ when this == CanNetworkInterfaceInfoIsNull => onCanNetworkInterfaceInfoIsNull(),
            _ when this == ObdNetworkInterfaceInfoIsNull => onObdNetworkInterfaceInfoIsNull(),
            _ when this ==
                NetworkInterfaceToRemoveAssociatedWithSignals => onNetworkInterfaceToRemoveAssociatedWithSignals(),
            _ when this ==
                VehicleMiddlewareNetworkInterfaceInfoIsNull => onVehicleMiddlewareNetworkInterfaceInfoIsNull(),
            _ when this ==
                CustomDecodingSignalNetworkInterfaceInfoIsNull => onCustomDecodingSignalNetworkInterfaceInfoIsNull(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuplicateNetworkInterface,
        Action onConflictingNetworkInterface,
        Action onNetworkInterfaceToAddAlreadyExists,
        Action onCanNetworkInterfaceInfoIsNull,
        Action onObdNetworkInterfaceInfoIsNull,
        Action onNetworkInterfaceToRemoveAssociatedWithSignals,
        Action onVehicleMiddlewareNetworkInterfaceInfoIsNull,
        Action onCustomDecodingSignalNetworkInterfaceInfoIsNull,
        Action<string> otherwise)
    {
        if (this == DuplicateNetworkInterface) onDuplicateNetworkInterface();
        else if (this == ConflictingNetworkInterface) onConflictingNetworkInterface();
        else if (this == NetworkInterfaceToAddAlreadyExists) onNetworkInterfaceToAddAlreadyExists();
        else if (this == CanNetworkInterfaceInfoIsNull) onCanNetworkInterfaceInfoIsNull();
        else if (this == ObdNetworkInterfaceInfoIsNull) onObdNetworkInterfaceInfoIsNull();
        else if (this ==
            NetworkInterfaceToRemoveAssociatedWithSignals) onNetworkInterfaceToRemoveAssociatedWithSignals();
        else if (this == VehicleMiddlewareNetworkInterfaceInfoIsNull) onVehicleMiddlewareNetworkInterfaceInfoIsNull();
        else if (this ==
            CustomDecodingSignalNetworkInterfaceInfoIsNull) onCustomDecodingSignalNetworkInterfaceInfoIsNull();
        else otherwise(Value);
    }
}
