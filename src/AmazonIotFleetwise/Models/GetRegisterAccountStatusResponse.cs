using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record GetRegisterAccountStatusResponse
{
    /// <summary>
    /// The unique ID of the Amazon Web Services account, provided at account creation.
    /// </summary>
    [JsonPropertyName("customerAccountId")]
    public required string CustomerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of registering your account and resources. The status can be one of: REGISTRATION_SUCCESS - The Amazon Web Services resource is successfully registered. REGISTRATION_PENDING - Amazon Web Services IoT FleetWise is processing the registration request. This process takes approximately five minutes to complete. REGISTRATION_FAILURE - Amazon Web Services IoT FleetWise can't register the AWS resource. Try again later.
    /// </summary>
    [JsonPropertyName("accountStatus")]
    public required AccountStatus AccountStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestreamRegistrationResponse")]
    public TimestreamRegistrationResponse? TimestreamRegistrationResponse { get; init; }

    [JsonPropertyName("iamRegistrationResponse")]
    public required IamRegistrationResponse IamRegistrationResponse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the account was registered, in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time this registration was last updated, in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonPropertyName("lastModificationTime")]
    public required DateTimeOffset LastModificationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
