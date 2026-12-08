using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DataPartitionUploadOptions
{
    /// <summary>
    /// The logical expression used to recognize what data to collect. For example, $variable.<c>Vehicle.OutsideAirTemperature</c> &amp;gt;= 105.0.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the condition language. Defaults to the most recent condition language version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditionLanguageVersion")]
    public int? ConditionLanguageVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
