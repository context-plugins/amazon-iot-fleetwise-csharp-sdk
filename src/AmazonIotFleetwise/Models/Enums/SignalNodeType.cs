using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The type of node in the signal catalog.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SignalNodeType>))]
public sealed class SignalNodeType : OpenStringEnum<SignalNodeType>
{
    private SignalNodeType(string value) : base(value)
    {
    }

    public static readonly SignalNodeType Sensor = new("SENSOR");

    public static readonly SignalNodeType Actuator = new("ACTUATOR");

    public static readonly SignalNodeType Attribute = new("ATTRIBUTE");

    public static readonly SignalNodeType Branch = new("BRANCH");

    public static readonly SignalNodeType CustomStruct = new("CUSTOM_STRUCT");

    public static readonly SignalNodeType CustomProperty = new("CUSTOM_PROPERTY");

    public TResult Match<TResult>(Func<TResult> onSensor,
        Func<TResult> onActuator,
        Func<TResult> onAttribute,
        Func<TResult> onBranch,
        Func<TResult> onCustomStruct,
        Func<TResult> onCustomProperty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sensor => onSensor(),
            _ when this == Actuator => onActuator(),
            _ when this == Attribute => onAttribute(),
            _ when this == Branch => onBranch(),
            _ when this == CustomStruct => onCustomStruct(),
            _ when this == CustomProperty => onCustomProperty(),
            _ => otherwise(Value)
        };

    public void Match(Action onSensor,
        Action onActuator,
        Action onAttribute,
        Action onBranch,
        Action onCustomStruct,
        Action onCustomProperty,
        Action<string> otherwise)
    {
        if (this == Sensor) onSensor();
        else if (this == Actuator) onActuator();
        else if (this == Attribute) onAttribute();
        else if (this == Branch) onBranch();
        else if (this == CustomStruct) onCustomStruct();
        else if (this == CustomProperty) onCustomProperty();
        else otherwise(Value);
    }
}
