using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record CreateDecoderManifestRequest
{
    /// <summary>
    /// The unique name of the decoder manifest to create.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the vehicle model (model manifest).
    /// </summary>
    [JsonPropertyName("modelManifestArn")]
    public required string ModelManifestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of information about signal decoders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalDecoders")]
    public IReadOnlyList<SignalDecoder>? SignalDecoders { get; init; }

    /// <summary>
    /// A list of information about available network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaces")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfaces { get; init; }

    /// <summary>
    /// Use default decoders for all unmapped signals in the model. You don't need to provide any detailed decoding information. Access to certain Amazon Web Services IoT FleetWise features is currently gated. For more information, see Amazon Web Services Region and feature availability in the Amazon Web Services IoT FleetWise Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultForUnmappedSignals")]
    public DefaultForUnmappedSignals? DefaultForUnmappedSignals { get; init; }

    /// <summary>
    /// Metadata that can be used to manage the decoder manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDecoderManifestRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ModelManifestArn.ValueEquals(other.ModelManifestArn)
            && SignalDecoders.ValueEquals(other.SignalDecoders)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && DefaultForUnmappedSignals.ValueEquals(other.DefaultForUnmappedSignals)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ModelManifestArn);
        hash.AddValue(SignalDecoders);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(DefaultForUnmappedSignals);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
