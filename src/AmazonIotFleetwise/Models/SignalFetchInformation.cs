using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record SignalFetchInformation
{
    /// <summary>
    /// The fully qualified name of the signal to be fetched.
    /// </summary>
    [JsonPropertyName("fullyQualifiedName")]
    public required string FullyQualifiedName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("signalFetchConfig")]
    public required SignalFetchConfig SignalFetchConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the condition language used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditionLanguageVersion")]
    public int? ConditionLanguageVersion { get; init; }

    /// <summary>
    /// The actions to be performed by the signal fetch.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<string> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SignalFetchInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FullyQualifiedName.ValueEquals(other.FullyQualifiedName)
            && SignalFetchConfig.ValueEquals(other.SignalFetchConfig)
            && ConditionLanguageVersion.ValueEquals(other.ConditionLanguageVersion)
            && Actions.ValueEquals(other.Actions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FullyQualifiedName);
        hash.AddValue(SignalFetchConfig);
        hash.AddValue(ConditionLanguageVersion);
        hash.AddValue(Actions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
