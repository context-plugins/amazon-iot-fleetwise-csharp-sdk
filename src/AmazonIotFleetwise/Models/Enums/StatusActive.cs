using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The state of the decoder manifest. If the status is ACTIVE, the decoder manifest can't be edited. If the status is marked DRAFT, you can edit the decoder manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActive>))]
public sealed class StatusActive : OpenStringEnum<StatusActive>
{
    private StatusActive(string value) : base(value)
    {
    }

    public static readonly StatusActive Active = new("ACTIVE");

    public static readonly StatusActive Draft = new("DRAFT");

    public static readonly StatusActive Invalid = new("INVALID");

    public static readonly StatusActive Validating = new("VALIDATING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDraft,
        Func<TResult> onInvalid,
        Func<TResult> onValidating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Draft => onDraft(),
            _ when this == Invalid => onInvalid(),
            _ when this == Validating => onValidating(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDraft, Action onInvalid, Action onValidating, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Draft) onDraft();
        else if (this == Invalid) onInvalid();
        else if (this == Validating) onValidating();
        else otherwise(Value);
    }
}
