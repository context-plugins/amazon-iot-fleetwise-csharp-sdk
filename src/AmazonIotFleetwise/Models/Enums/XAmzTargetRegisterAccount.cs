using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterAccount>))]
public sealed class XAmzTargetRegisterAccount : OpenStringEnum<XAmzTargetRegisterAccount>
{
    private XAmzTargetRegisterAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterAccount IoTAutobahnControlPlaneRegisterAccount = new(
        "IoTAutobahnControlPlane.RegisterAccount");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneRegisterAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoTAutobahnControlPlaneRegisterAccount => onIoTAutobahnControlPlaneRegisterAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneRegisterAccount, Action<string> otherwise)
    {
        if (this == IoTAutobahnControlPlaneRegisterAccount) onIoTAutobahnControlPlaneRegisterAccount();
        else otherwise(Value);
    }
}
