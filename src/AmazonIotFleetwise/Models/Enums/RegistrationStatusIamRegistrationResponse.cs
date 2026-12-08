using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The status of registering your IAM resource. The status can be one of REGISTRATION_SUCCESS, REGISTRATION_PENDING, REGISTRATION_FAILURE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationStatusIamRegistrationResponse>))]
public sealed class RegistrationStatusIamRegistrationResponse : OpenStringEnum<RegistrationStatusIamRegistrationResponse>
{
    private RegistrationStatusIamRegistrationResponse(string value) : base(value)
    {
    }

    public static readonly RegistrationStatusIamRegistrationResponse RegistrationPending = new("REGISTRATION_PENDING");

    public static readonly RegistrationStatusIamRegistrationResponse RegistrationSuccess = new("REGISTRATION_SUCCESS");

    public static readonly RegistrationStatusIamRegistrationResponse RegistrationFailure = new("REGISTRATION_FAILURE");

    public TResult Match<TResult>(Func<TResult> onRegistrationPending,
        Func<TResult> onRegistrationSuccess,
        Func<TResult> onRegistrationFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RegistrationPending => onRegistrationPending(),
            _ when this == RegistrationSuccess => onRegistrationSuccess(),
            _ when this == RegistrationFailure => onRegistrationFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistrationPending,
        Action onRegistrationSuccess,
        Action onRegistrationFailure,
        Action<string> otherwise)
    {
        if (this == RegistrationPending) onRegistrationPending();
        else if (this == RegistrationSuccess) onRegistrationSuccess();
        else if (this == RegistrationFailure) onRegistrationFailure();
        else otherwise(Value);
    }
}
