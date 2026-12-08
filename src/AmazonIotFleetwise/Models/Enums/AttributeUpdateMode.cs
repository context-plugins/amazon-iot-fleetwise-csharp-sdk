using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The method the specified attributes will update the existing attributes on the vehicle. UseOverwite to replace the vehicle attributes with the specified attributes. Or use Merge to combine all attributes. This is required if attributes are present in the input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeUpdateMode>))]
public sealed class AttributeUpdateMode : OpenStringEnum<AttributeUpdateMode>
{
    private AttributeUpdateMode(string value) : base(value)
    {
    }

    public static readonly AttributeUpdateMode Overwrite = new("Overwrite");

    public static readonly AttributeUpdateMode Merge = new("Merge");

    public TResult Match<TResult>(Func<TResult> onOverwrite, Func<TResult> onMerge, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Overwrite => onOverwrite(),
            _ when this == Merge => onMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverwrite, Action onMerge, Action<string> otherwise)
    {
        if (this == Overwrite) onOverwrite();
        else if (this == Merge) onMerge();
        else otherwise(Value);
    }
}
