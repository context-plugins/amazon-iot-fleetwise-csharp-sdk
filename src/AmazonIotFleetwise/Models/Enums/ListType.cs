using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The type of list of the structured message list definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ListType>))]
public sealed class ListType : OpenStringEnum<ListType>
{
    private ListType(string value) : base(value)
    {
    }

    public static readonly ListType FixedCapacity = new("FIXED_CAPACITY");

    public static readonly ListType DynamicUnboundedCapacity = new("DYNAMIC_UNBOUNDED_CAPACITY");

    public static readonly ListType DynamicBoundedCapacity = new("DYNAMIC_BOUNDED_CAPACITY");

    public TResult Match<TResult>(Func<TResult> onFixedCapacity,
        Func<TResult> onDynamicUnboundedCapacity,
        Func<TResult> onDynamicBoundedCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FixedCapacity => onFixedCapacity(),
            _ when this == DynamicUnboundedCapacity => onDynamicUnboundedCapacity(),
            _ when this == DynamicBoundedCapacity => onDynamicBoundedCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixedCapacity,
        Action onDynamicUnboundedCapacity,
        Action onDynamicBoundedCapacity,
        Action<string> otherwise)
    {
        if (this == FixedCapacity) onFixedCapacity();
        else if (this == DynamicUnboundedCapacity) onDynamicUnboundedCapacity();
        else if (this == DynamicBoundedCapacity) onDynamicBoundedCapacity();
        else otherwise(Value);
    }
}
