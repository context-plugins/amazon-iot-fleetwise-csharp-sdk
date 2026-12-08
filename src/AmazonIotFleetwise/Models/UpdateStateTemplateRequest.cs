using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record UpdateStateTemplateRequest
{
    /// <summary>
    /// The unique ID of the state template.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the state template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Add signals from which data is collected as part of the state template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplatePropertiesToAdd")]
    public IReadOnlyList<string>? StateTemplatePropertiesToAdd { get; init; }

    /// <summary>
    /// Remove signals from which data is collected as part of the state template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateTemplatePropertiesToRemove")]
    public IReadOnlyList<string>? StateTemplatePropertiesToRemove { get; init; }

    /// <summary>
    /// A list of vehicle attributes to associate with the payload published on the state template's MQTT topic. (See Processing last known state vehicle data using MQTT messaging). For example, if you add Vehicle.Attributes.Make and Vehicle.Attributes.Model attributes, Amazon Web Services IoT FleetWise will enrich the protobuf encoded payload with those attributes in the extraDimensions field. Default: An empty array
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataExtraDimensions")]
    public IReadOnlyList<string>? DataExtraDimensions { get; init; }

    /// <summary>
    /// A list of vehicle attributes to associate with user properties of the messages published on the state template's MQTT topic. (See Processing last known state vehicle data using MQTT messaging). For example, if you add Vehicle.Attributes.Make and Vehicle.Attributes.Model attributes, Amazon Web Services IoT FleetWise will include these attributes as User Properties with the MQTT message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataExtraDimensions")]
    public IReadOnlyList<string>? MetadataExtraDimensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateStateTemplateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && Description.ValueEquals(other.Description)
            && StateTemplatePropertiesToAdd.ValueEquals(other.StateTemplatePropertiesToAdd)
            && StateTemplatePropertiesToRemove.ValueEquals(other.StateTemplatePropertiesToRemove)
            && DataExtraDimensions.ValueEquals(other.DataExtraDimensions)
            && MetadataExtraDimensions.ValueEquals(other.MetadataExtraDimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(Description);
        hash.AddValue(StateTemplatePropertiesToAdd);
        hash.AddValue(StateTemplatePropertiesToRemove);
        hash.AddValue(DataExtraDimensions);
        hash.AddValue(MetadataExtraDimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
