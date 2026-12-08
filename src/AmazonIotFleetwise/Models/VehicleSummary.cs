using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record VehicleSummary
{
    /// <summary>
    /// The unique ID of the vehicle.
    /// </summary>
    [JsonPropertyName("vehicleName")]
    public required string VehicleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the vehicle.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of a vehicle model (model manifest) associated with the vehicle.
    /// </summary>
    [JsonPropertyName("modelManifestArn")]
    public required string ModelManifestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of a decoder manifest associated with the vehicle.
    /// </summary>
    [JsonPropertyName("decoderManifestArn")]
    public required string DecoderManifestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the vehicle was created in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time the vehicle was last updated in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonPropertyName("lastModificationTime")]
    public required DateTimeOffset LastModificationTime { get; init; }

    /// <summary>
    /// Static information about a vehicle in a key-value pair. For example: "engineType" : "1.3 L R2"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VehicleSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VehicleName.ValueEquals(other.VehicleName)
            && Arn.ValueEquals(other.Arn)
            && ModelManifestArn.ValueEquals(other.ModelManifestArn)
            && DecoderManifestArn.ValueEquals(other.DecoderManifestArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModificationTime.ValueEquals(other.LastModificationTime)
            && Attributes.ValueEquals(other.Attributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VehicleName);
        hash.AddValue(Arn);
        hash.AddValue(ModelManifestArn);
        hash.AddValue(DecoderManifestArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModificationTime);
        hash.AddValue(Attributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
