using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record ConditionBasedCollectionScheme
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
    /// The minimum duration of time between two triggering events to collect data, in milliseconds. If a signal changes often, you might want to collect data at a slower rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumTriggerIntervalMs")]
    public int? MinimumTriggerIntervalMs { get; init; }

    /// <summary>
    /// Whether to collect data for all triggering events (ALWAYS). Specify (RISING_EDGE), or specify only when the condition first evaluates to false. For example, triggering on "AirbagDeployed"; Users aren't interested on triggering when the airbag is already exploded; they only care about the change from not deployed =&amp;gt; deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerMode")]
    public TriggerMode? TriggerMode { get; init; }

    /// <summary>
    /// Specifies the version of the conditional expression language.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditionLanguageVersion")]
    public int? ConditionLanguageVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
