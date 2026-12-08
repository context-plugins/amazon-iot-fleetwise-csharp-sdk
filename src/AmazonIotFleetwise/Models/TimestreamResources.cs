using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record TimestreamResources
{
    /// <summary>
    /// The name of the registered Amazon Timestream database.
    /// </summary>
    [JsonPropertyName("timestreamDatabaseName")]
    public required string TimestreamDatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the registered Amazon Timestream database table.
    /// </summary>
    [JsonPropertyName("timestreamTableName")]
    public required string TimestreamTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
