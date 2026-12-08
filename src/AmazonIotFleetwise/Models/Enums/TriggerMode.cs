using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Whether to collect data for all triggering events (ALWAYS). Specify (RISING_EDGE), or specify only when the condition first evaluates to false. For example, triggering on "AirbagDeployed"; Users aren't interested on triggering when the airbag is already exploded; they only care about the change from not deployed =&amp;gt; deployed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerMode>))]
public sealed class TriggerMode : OpenStringEnum<TriggerMode>
{
    private TriggerMode(string value) : base(value)
    {
    }

    public static readonly TriggerMode Always = new("ALWAYS");

    public static readonly TriggerMode RisingEdge = new("RISING_EDGE");

    public TResult Match<TResult>(Func<TResult> onAlways,
        Func<TResult> onRisingEdge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Always => onAlways(),
            _ when this == RisingEdge => onRisingEdge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlways, Action onRisingEdge, Action<string> otherwise)
    {
        if (this == Always) onAlways();
        else if (this == RisingEdge) onRisingEdge();
        else otherwise(Value);
    }
}
