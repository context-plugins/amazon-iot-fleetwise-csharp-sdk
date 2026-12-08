using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record CreateVehicleRequest
{
    /// <summary>
    /// The unique ID of the vehicle to create.
    /// </summary>
    [JsonPropertyName("vehicleName")]
    public required string VehicleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name ARN of a vehicle model.
    /// </summary>
    [JsonPropertyName("modelManifestArn")]
    public required string ModelManifestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of a decoder manifest.
    /// </summary>
    [JsonPropertyName("decoderManifestArn")]
    public required string DecoderManifestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Static information about a vehicle in a key-value pair. For example: "engineType" : "1.3 L R2" To use attributes with Campaigns or State Templates, you must include them using the request parameters dataExtraDimensions and/or metadataExtraDimensions (for state templates only) when creating your campaign/state template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An option to create a new Amazon Web Services IoT thing when creating a vehicle, or to validate an existing Amazon Web Services IoT thing as a vehicle. Default:
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associationBehavior")]
    public AssociationBehaviorCreateVehicleRequest? AssociationBehavior { get; init; }

    /// <summary>
    /// Metadata that can be used to manage the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Associate state templates with the vehicle. You can monitor the last known state of the vehicle in near real time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplates")]
    public IReadOnlyList<StateTemplateAssociation>? StateTemplates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVehicleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VehicleName.ValueEquals(other.VehicleName)
            && ModelManifestArn.ValueEquals(other.ModelManifestArn)
            && DecoderManifestArn.ValueEquals(other.DecoderManifestArn)
            && Attributes.ValueEquals(other.Attributes)
            && AssociationBehavior.ValueEquals(other.AssociationBehavior)
            && Tags.ValueEquals(other.Tags)
            && StateTemplates.ValueEquals(other.StateTemplates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VehicleName);
        hash.AddValue(ModelManifestArn);
        hash.AddValue(DecoderManifestArn);
        hash.AddValue(Attributes);
        hash.AddValue(AssociationBehavior);
        hash.AddValue(Tags);
        hash.AddValue(StateTemplates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
