using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record TimestreamRegistrationResponse
{
    /// <summary>
    /// The name of the Timestream database.
    /// </summary>
    [JsonPropertyName("timestreamDatabaseName")]
    public required string TimestreamDatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Timestream database table.
    /// </summary>
    [JsonPropertyName("timestreamTableName")]
    public required string TimestreamTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Timestream database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestreamDatabaseArn")]
    public string? TimestreamDatabaseArn { get; init; }

    /// <summary>
    /// The ARN of the Timestream database table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestreamTableArn")]
    public string? TimestreamTableArn { get; init; }

    /// <summary>
    /// The status of registering your Amazon Timestream resources. The status can be one of REGISTRATION_SUCCESS, REGISTRATION_PENDING, REGISTRATION_FAILURE.
    /// </summary>
    [JsonPropertyName("registrationStatus")]
    public required RegistrationStatus RegistrationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message associated with a registration error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
