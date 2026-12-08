using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// An option to create a new Amazon Web Services IoT thing when creating a vehicle, or to validate an existing thing as a vehicle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssociationBehavior>))]
public sealed class AssociationBehavior : OpenStringEnum<AssociationBehavior>
{
    private AssociationBehavior(string value) : base(value)
    {
    }

    public static readonly AssociationBehavior CreateIotThing = new("CreateIotThing");

    public static readonly AssociationBehavior ValidateIotThingExists = new("ValidateIotThingExists");

    public TResult Match<TResult>(Func<TResult> onCreateIotThing,
        Func<TResult> onValidateIotThingExists,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateIotThing => onCreateIotThing(),
            _ when this == ValidateIotThingExists => onValidateIotThingExists(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateIotThing, Action onValidateIotThingExists, Action<string> otherwise)
    {
        if (this == CreateIotThing) onCreateIotThing();
        else if (this == ValidateIotThingExists) onValidateIotThingExists();
        else otherwise(Value);
    }
}
