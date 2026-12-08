using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Use default decoders for all unmapped signals in the model. You don't need to provide any detailed decoding information. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultForUnmappedSignals>))]
public sealed class DefaultForUnmappedSignals : OpenStringEnum<DefaultForUnmappedSignals>
{
    private DefaultForUnmappedSignals(string value) : base(value)
    {
    }

    public static readonly DefaultForUnmappedSignals CustomDecoding = new("CUSTOM_DECODING");

    public TResult Match<TResult>(Func<TResult> onCustomDecoding, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomDecoding => onCustomDecoding(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomDecoding, Action<string> otherwise)
    {
        if (this == CustomDecoding) onCustomDecoding();
        else otherwise(Value);
    }
}
