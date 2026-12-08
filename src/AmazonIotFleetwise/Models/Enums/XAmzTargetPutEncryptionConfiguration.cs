using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutEncryptionConfiguration>))]
public sealed class XAmzTargetPutEncryptionConfiguration : OpenStringEnum<XAmzTargetPutEncryptionConfiguration>
{
    private XAmzTargetPutEncryptionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutEncryptionConfiguration IoTAutobahnControlPlanePutEncryptionConfiguration = new(
        "IoTAutobahnControlPlane.PutEncryptionConfiguration");

    public TResult Match<TResult>(Func<TResult> onIoTAutobahnControlPlanePutEncryptionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                IoTAutobahnControlPlanePutEncryptionConfiguration => onIoTAutobahnControlPlanePutEncryptionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoTAutobahnControlPlanePutEncryptionConfiguration, Action<string> otherwise)
    {
        if (this ==
            IoTAutobahnControlPlanePutEncryptionConfiguration) onIoTAutobahnControlPlanePutEncryptionConfiguration();
        else otherwise(Value);
    }
}
