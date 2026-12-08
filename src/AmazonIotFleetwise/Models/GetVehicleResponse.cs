using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record GetVehicleResponse
{
    /// <summary>
    /// The ID of the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vehicleName")]
    public string? VehicleName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the vehicle to retrieve information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The ARN of a vehicle model (model manifest) associated with the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelManifestArn")]
    public string? ModelManifestArn { get; init; }

    /// <summary>
    /// The ARN of a decoder manifest associated with the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decoderManifestArn")]
    public string? DecoderManifestArn { get; init; }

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

    /// <summary>
    /// State templates associated with the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplates")]
    public IReadOnlyList<StateTemplateAssociation>? StateTemplates { get; init; }

    /// <summary>
    /// The time the vehicle was created in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The time the vehicle was last updated in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModificationTime")]
    public DateTimeOffset? LastModificationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetVehicleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VehicleName.ValueEquals(other.VehicleName)
            && Arn.ValueEquals(other.Arn)
            && ModelManifestArn.ValueEquals(other.ModelManifestArn)
            && DecoderManifestArn.ValueEquals(other.DecoderManifestArn)
            && Attributes.ValueEquals(other.Attributes)
            && StateTemplates.ValueEquals(other.StateTemplates)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModificationTime.ValueEquals(other.LastModificationTime)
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
        hash.AddValue(Attributes);
        hash.AddValue(StateTemplates);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModificationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
