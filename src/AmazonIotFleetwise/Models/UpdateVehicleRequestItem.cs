using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record UpdateVehicleRequestItem
{
    /// <summary>
    /// The unique ID of the vehicle to update.
    /// </summary>
    [JsonPropertyName("vehicleName")]
    public required string VehicleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the vehicle model (model manifest) associated with the vehicle to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelManifestArn")]
    public string? ModelManifestArn { get; init; }

    /// <summary>
    /// The ARN of the signal decoder manifest associated with the vehicle to update.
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
    /// The method the specified attributes will update the existing attributes on the vehicle. UseOverwite to replace the vehicle attributes with the specified attributes. Or use Merge to combine all attributes. This is required if attributes are present in the input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributeUpdateMode")]
    public AttributeUpdateMode? AttributeUpdateMode { get; init; }

    /// <summary>
    /// Associate additional state templates to track the state of the vehicle. State templates determine which signal updates the vehicle sends to the cloud.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplatesToAdd")]
    public IReadOnlyList<StateTemplateAssociation>? StateTemplatesToAdd { get; init; }

    /// <summary>
    /// Remove existing state template associations from the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplatesToRemove")]
    public IReadOnlyList<string>? StateTemplatesToRemove { get; init; }

    /// <summary>
    /// Change the stateTemplateUpdateStrategy of state templates already associated with the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplatesToUpdate")]
    public IReadOnlyList<StateTemplateAssociation>? StateTemplatesToUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateVehicleRequestItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VehicleName.ValueEquals(other.VehicleName)
            && ModelManifestArn.ValueEquals(other.ModelManifestArn)
            && DecoderManifestArn.ValueEquals(other.DecoderManifestArn)
            && Attributes.ValueEquals(other.Attributes)
            && AttributeUpdateMode.ValueEquals(other.AttributeUpdateMode)
            && StateTemplatesToAdd.ValueEquals(other.StateTemplatesToAdd)
            && StateTemplatesToRemove.ValueEquals(other.StateTemplatesToRemove)
            && StateTemplatesToUpdate.ValueEquals(other.StateTemplatesToUpdate)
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
        hash.AddValue(AttributeUpdateMode);
        hash.AddValue(StateTemplatesToAdd);
        hash.AddValue(StateTemplatesToRemove);
        hash.AddValue(StateTemplatesToUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
