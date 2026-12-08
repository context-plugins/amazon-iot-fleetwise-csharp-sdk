using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsIoTFleetWiseOperationsApi>))]
public sealed class XAmzTargetAwsIoTFleetWiseOperationsApi : OpenStringEnum<XAmzTargetAwsIoTFleetWiseOperationsApi>
{
    private XAmzTargetAwsIoTFleetWiseOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsIoTFleetWiseOperationsApi IoTAutobahnControlPlaneGetEncryptionConfiguration = new(
        "IoTAutobahnControlPlane.GetEncryptionConfiguration");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlaneGetEncryptionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlaneGetEncryptionConfiguration => onIoTAutobahnControlPlaneGetEncryptionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlaneGetEncryptionConfiguration, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlaneGetEncryptionConfiguration) onIoTAutobahnControlPlaneGetEncryptionConfiguration();
        else otherwise(Value);
    }
}
