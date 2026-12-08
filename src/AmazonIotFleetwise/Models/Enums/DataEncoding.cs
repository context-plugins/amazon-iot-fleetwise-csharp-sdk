using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Indicates whether the property is binary data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataEncoding>))]
public sealed class DataEncoding : OpenStringEnum<DataEncoding>
{
    private DataEncoding(string value) : base(value)
    {
    }

    public static readonly DataEncoding Binary = new("BINARY");

    public static readonly DataEncoding Typed = new("TYPED");

    public TResult Match<TResult>(Func<TResult> onBinary, Func<TResult> onTyped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Binary => onBinary(),
            _ when this == Typed => onTyped(),
            _ => otherwise(Value)
        };

    public void Match(Action onBinary, Action onTyped, Action<string> otherwise)
    {
        if (this == Binary) onBinary();
        else if (this == Typed) onTyped();
        else otherwise(Value);
    }
}
