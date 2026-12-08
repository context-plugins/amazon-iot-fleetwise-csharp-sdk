using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Whether to compress signals before transmitting data to Amazon Web Services IoT FleetWise. If OFF is specified, the signals aren't compressed. If it's not specified, SNAPPY is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionGetCampaignResponse>))]
public sealed class CompressionGetCampaignResponse : OpenStringEnum<CompressionGetCampaignResponse>
{
    private CompressionGetCampaignResponse(string value) : base(value)
    {
    }

    public static readonly CompressionGetCampaignResponse Off = new("OFF");

    public static readonly CompressionGetCampaignResponse Snappy = new("SNAPPY");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onSnappy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Snappy => onSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onSnappy, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Snappy) onSnappy();
        else otherwise(Value);
    }
}
