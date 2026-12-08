using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record UpdateDecoderManifestRequest
{
    /// <summary>
    /// The name of the decoder manifest to update.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the decoder manifest to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of information about decoding additional signals to add to the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalDecodersToAdd")]
    public IReadOnlyList<SignalDecoder>? SignalDecodersToAdd { get; init; }

    /// <summary>
    /// A list of updated information about decoding signals to update in the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalDecodersToUpdate")]
    public IReadOnlyList<SignalDecoder>? SignalDecodersToUpdate { get; init; }

    /// <summary>
    /// A list of signal decoders to remove from the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalDecodersToRemove")]
    public IReadOnlyList<string>? SignalDecodersToRemove { get; init; }

    /// <summary>
    /// A list of information about the network interfaces to add to the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfacesToAdd")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfacesToAdd { get; init; }

    /// <summary>
    /// A list of information about the network interfaces to update in the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfacesToUpdate")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfacesToUpdate { get; init; }

    /// <summary>
    /// A list of network interfaces to remove from the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfacesToRemove")]
    public IReadOnlyList<string>? NetworkInterfacesToRemove { get; init; }

    /// <summary>
    /// The state of the decoder manifest. If the status is ACTIVE, the decoder manifest can't be edited. If the status is DRAFT, you can edit the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusUpdateDecoderManifestRequest? Status { get; init; }

    /// <summary>
    /// Use default decoders for all unmapped signals in the model. You don't need to provide any detailed decoding information. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultForUnmappedSignals")]
    public DefaultForUnmappedSignals? DefaultForUnmappedSignals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDecoderManifestRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SignalDecodersToAdd.ValueEquals(other.SignalDecodersToAdd)
            && SignalDecodersToUpdate.ValueEquals(other.SignalDecodersToUpdate)
            && SignalDecodersToRemove.ValueEquals(other.SignalDecodersToRemove)
            && NetworkInterfacesToAdd.ValueEquals(other.NetworkInterfacesToAdd)
            && NetworkInterfacesToUpdate.ValueEquals(other.NetworkInterfacesToUpdate)
            && NetworkInterfacesToRemove.ValueEquals(other.NetworkInterfacesToRemove)
            && Status.ValueEquals(other.Status)
            && DefaultForUnmappedSignals.ValueEquals(other.DefaultForUnmappedSignals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SignalDecodersToAdd);
        hash.AddValue(SignalDecodersToUpdate);
        hash.AddValue(SignalDecodersToRemove);
        hash.AddValue(NetworkInterfacesToAdd);
        hash.AddValue(NetworkInterfacesToUpdate);
        hash.AddValue(NetworkInterfacesToRemove);
        hash.AddValue(Status);
        hash.AddValue(DefaultForUnmappedSignals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
