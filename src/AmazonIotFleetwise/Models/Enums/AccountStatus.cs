using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The status of registering your account and resources. The status can be one of: REGISTRATION_SUCCESS - The Amazon Web Services resource is successfully registered. REGISTRATION_PENDING - Amazon Web Services IoT FleetWise is processing the registration request. This process takes approximately five minutes to complete. REGISTRATION_FAILURE - Amazon Web Services IoT FleetWise can't register the AWS resource. Try again later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountStatus>))]
public sealed class AccountStatus : OpenStringEnum<AccountStatus>
{
    private AccountStatus(string value) : base(value)
    {
    }

    public static readonly AccountStatus RegistrationPending = new("REGISTRATION_PENDING");

    public static readonly AccountStatus RegistrationSuccess = new("REGISTRATION_SUCCESS");

    public static readonly AccountStatus RegistrationFailure = new("REGISTRATION_FAILURE");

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
