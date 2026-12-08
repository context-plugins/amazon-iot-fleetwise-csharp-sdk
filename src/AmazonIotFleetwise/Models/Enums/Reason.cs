using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// A message about why the signal decoder isn't valid.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason DuplicateSignal = new("DUPLICATE_SIGNAL");

    public static readonly Reason ConflictingSignal = new("CONFLICTING_SIGNAL");

    public static readonly Reason SignalToAddAlreadyExists = new("SIGNAL_TO_ADD_ALREADY_EXISTS");

    public static readonly Reason SignalNotAssociatedWithNetworkInterface = new(
        "SIGNAL_NOT_ASSOCIATED_WITH_NETWORK_INTERFACE");

    public static readonly Reason NetworkInterfaceTypeIncompatibleWithSignalDecoderType = new(
        "NETWORK_INTERFACE_TYPE_INCOMPATIBLE_WITH_SIGNAL_DECODER_TYPE");

    public static readonly Reason SignalNotInModel = new("SIGNAL_NOT_IN_MODEL");

    public static readonly Reason CanSignalInfoIsNull = new("CAN_SIGNAL_INFO_IS_NULL");

    public static readonly Reason ObdSignalInfoIsNull = new("OBD_SIGNAL_INFO_IS_NULL");

    public static readonly Reason NoDecoderInfoForSignalInModel = new("NO_DECODER_INFO_FOR_SIGNAL_IN_MODEL");

    public static readonly Reason MessageSignalInfoIsNull = new("MESSAGE_SIGNAL_INFO_IS_NULL");

    public static readonly Reason SignalDecoderTypeIncompatibleWithMessageSignalType = new(
        "SIGNAL_DECODER_TYPE_INCOMPATIBLE_WITH_MESSAGE_SIGNAL_TYPE");

    public static readonly Reason StructSizeMismatch = new("STRUCT_SIZE_MISMATCH");

    public static readonly Reason NoSignalInCatalogForDecoderSignal = new("NO_SIGNAL_IN_CATALOG_FOR_DECODER_SIGNAL");

    public static readonly Reason SignalDecoderIncompatibleWithSignalCatalog = new(
        "SIGNAL_DECODER_INCOMPATIBLE_WITH_SIGNAL_CATALOG");

    public static readonly Reason EmptyMessageSignal = new("EMPTY_MESSAGE_SIGNAL");

    public static readonly Reason CustomDecodingSignalInfoIsNull = new("CUSTOM_DECODING_SIGNAL_INFO_IS_NULL");

    public TResult Match<TResult>(Func<TResult> onDuplicateSignal,
        Func<TResult> onConflictingSignal,
        Func<TResult> onSignalToAddAlreadyExists,
        Func<TResult> onSignalNotAssociatedWithNetworkInterface,
        Func<TResult> onNetworkInterfaceTypeIncompatibleWithSignalDecoderType,
        Func<TResult> onSignalNotInModel,
        Func<TResult> onCanSignalInfoIsNull,
        Func<TResult> onObdSignalInfoIsNull,
        Func<TResult> onNoDecoderInfoForSignalInModel,
        Func<TResult> onMessageSignalInfoIsNull,
        Func<TResult> onSignalDecoderTypeIncompatibleWithMessageSignalType,
        Func<TResult> onStructSizeMismatch,
        Func<TResult> onNoSignalInCatalogForDecoderSignal,
        Func<TResult> onSignalDecoderIncompatibleWithSignalCatalog,
        Func<TResult> onEmptyMessageSignal,
        Func<TResult> onCustomDecodingSignalInfoIsNull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DuplicateSignal => onDuplicateSignal(),
            _ when this == ConflictingSignal => onConflictingSignal(),
            _ when this == SignalToAddAlreadyExists => onSignalToAddAlreadyExists(),
            _ when this == SignalNotAssociatedWithNetworkInterface => onSignalNotAssociatedWithNetworkInterface(),
            _ when this ==
                NetworkInterfaceTypeIncompatibleWithSignalDecoderType => onNetworkInterfaceTypeIncompatibleWithSignalDecoderType(),
            _ when this == SignalNotInModel => onSignalNotInModel(),
            _ when this == CanSignalInfoIsNull => onCanSignalInfoIsNull(),
            _ when this == ObdSignalInfoIsNull => onObdSignalInfoIsNull(),
            _ when this == NoDecoderInfoForSignalInModel => onNoDecoderInfoForSignalInModel(),
            _ when this == MessageSignalInfoIsNull => onMessageSignalInfoIsNull(),
            _ when this ==
                SignalDecoderTypeIncompatibleWithMessageSignalType => onSignalDecoderTypeIncompatibleWithMessageSignalType(),
            _ when this == StructSizeMismatch => onStructSizeMismatch(),
            _ when this == NoSignalInCatalogForDecoderSignal => onNoSignalInCatalogForDecoderSignal(),
            _ when this == SignalDecoderIncompatibleWithSignalCatalog => onSignalDecoderIncompatibleWithSignalCatalog(),
            _ when this == EmptyMessageSignal => onEmptyMessageSignal(),
            _ when this == CustomDecodingSignalInfoIsNull => onCustomDecodingSignalInfoIsNull(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuplicateSignal,
        Action onConflictingSignal,
        Action onSignalToAddAlreadyExists,
        Action onSignalNotAssociatedWithNetworkInterface,
        Action onNetworkInterfaceTypeIncompatibleWithSignalDecoderType,
        Action onSignalNotInModel,
        Action onCanSignalInfoIsNull,
        Action onObdSignalInfoIsNull,
        Action onNoDecoderInfoForSignalInModel,
        Action onMessageSignalInfoIsNull,
        Action onSignalDecoderTypeIncompatibleWithMessageSignalType,
        Action onStructSizeMismatch,
        Action onNoSignalInCatalogForDecoderSignal,
        Action onSignalDecoderIncompatibleWithSignalCatalog,
        Action onEmptyMessageSignal,
        Action onCustomDecodingSignalInfoIsNull,
        Action<string> otherwise)
    {
        if (this == DuplicateSignal) onDuplicateSignal();
        else if (this == ConflictingSignal) onConflictingSignal();
        else if (this == SignalToAddAlreadyExists) onSignalToAddAlreadyExists();
        else if (this == SignalNotAssociatedWithNetworkInterface) onSignalNotAssociatedWithNetworkInterface();
        else if (this ==
            NetworkInterfaceTypeIncompatibleWithSignalDecoderType) onNetworkInterfaceTypeIncompatibleWithSignalDecoderType();
        else if (this == SignalNotInModel) onSignalNotInModel();
        else if (this == CanSignalInfoIsNull) onCanSignalInfoIsNull();
        else if (this == ObdSignalInfoIsNull) onObdSignalInfoIsNull();
        else if (this == NoDecoderInfoForSignalInModel) onNoDecoderInfoForSignalInModel();
        else if (this == MessageSignalInfoIsNull) onMessageSignalInfoIsNull();
        else if (this ==
            SignalDecoderTypeIncompatibleWithMessageSignalType) onSignalDecoderTypeIncompatibleWithMessageSignalType();
        else if (this == StructSizeMismatch) onStructSizeMismatch();
        else if (this == NoSignalInCatalogForDecoderSignal) onNoSignalInCatalogForDecoderSignal();
        else if (this == SignalDecoderIncompatibleWithSignalCatalog) onSignalDecoderIncompatibleWithSignalCatalog();
        else if (this == EmptyMessageSignal) onEmptyMessageSignal();
        else if (this == CustomDecodingSignalInfoIsNull) onCustomDecodingSignalInfoIsNull();
        else otherwise(Value);
    }
}
