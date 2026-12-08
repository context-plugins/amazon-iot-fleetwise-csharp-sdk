using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The type of log to send data to Amazon CloudWatch Logs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogType>))]
public sealed class LogType : OpenStringEnum<LogType>
{
    private LogType(string value) : base(value)
    {
    }

    public static readonly LogType Off = new("OFF");

    public static readonly LogType Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onError, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
