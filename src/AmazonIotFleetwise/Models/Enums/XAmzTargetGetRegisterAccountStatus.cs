using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRegisterAccountStatus>))]
public sealed class XAmzTargetGetRegisterAccountStatus : OpenStringEnum<XAmzTargetGetRegisterAccountStatus>
{
    private XAmzTargetGetRegisterAccountStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRegisterAccountStatus IoTAutobahnControlPlaneGetRegisterAccountStatus = new(
        "IoTAutobahnControlPlane.GetRegisterAccountStatus");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetRegisterAccountStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneGetRegisterAccountStatus => onIoTAutobahnControlPlaneGetRegisterAccountStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetRegisterAccountStatus, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlaneGetRegisterAccountStatus) onIoTAutobahnControlPlaneGetRegisterAccountStatus();
        else otherwise(Value);
    }
}
