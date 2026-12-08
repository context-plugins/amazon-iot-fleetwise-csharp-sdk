using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// An option to create a new Amazon Web Services IoT thing when creating a vehicle, or to validate an existing Amazon Web Services IoT thing as a vehicle. Default:
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssociationBehaviorCreateVehicleRequest>))]
public sealed class AssociationBehaviorCreateVehicleRequest : OpenStringEnum<AssociationBehaviorCreateVehicleRequest>
{
    private AssociationBehaviorCreateVehicleRequest(string value) : base(value)
    {
    }

    public static readonly AssociationBehaviorCreateVehicleRequest CreateIotThing = new("CreateIotThing");

    public static readonly AssociationBehaviorCreateVehicleRequest ValidateIotThingExists = new(
        "ValidateIotThingExists");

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
