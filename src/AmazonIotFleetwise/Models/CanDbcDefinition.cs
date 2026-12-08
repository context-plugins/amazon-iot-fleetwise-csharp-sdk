using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record CanDbcDefinition
{
    /// <summary>
    /// Contains information about a network interface.
    /// </summary>
    [JsonPropertyName("networkInterface")]
    public required string NetworkInterface
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of DBC files. You can upload only one DBC file for each network interface and specify up to five (inclusive) files in the list. The DBC file can be a maximum size of 200 MB.
    /// </summary>
    [JsonPropertyName("canDbcFiles")]
    public required IReadOnlyList<string> CanDbcFiles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pairs every signal specified in your vehicle model with a signal decoder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalsMap")]
    public IReadOnlyDictionary<string, string>? SignalsMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CanDbcDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterface.ValueEquals(other.NetworkInterface)
            && CanDbcFiles.ValueEquals(other.CanDbcFiles)
            && SignalsMap.ValueEquals(other.SignalsMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterface);
        hash.AddValue(CanDbcFiles);
        hash.AddValue(SignalsMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
