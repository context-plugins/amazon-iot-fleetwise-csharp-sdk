using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record DecoderManifestValidationExceptionError
{
    /// <summary>
    /// The request couldn't be completed because of invalid signals in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalidSignals")]
    public IReadOnlyList<InvalidSignalDecoder>? InvalidSignals { get; init; }

    /// <summary>
    /// The request couldn't be completed because of invalid network interfaces in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalidNetworkInterfaces")]
    public IReadOnlyList<InvalidNetworkInterface>? InvalidNetworkInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DecoderManifestValidationExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvalidSignals.ValueEquals(other.InvalidSignals)
            && InvalidNetworkInterfaces.ValueEquals(other.InvalidNetworkInterfaces)
            && Message.ValueEquals(other.Message)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvalidSignals);
        hash.AddValue(InvalidNetworkInterfaces);
        hash.AddValue(Message);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
