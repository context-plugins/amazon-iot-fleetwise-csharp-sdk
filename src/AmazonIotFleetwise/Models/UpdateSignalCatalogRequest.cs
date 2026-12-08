using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record UpdateSignalCatalogRequest
{
    /// <summary>
    /// The name of the signal catalog to update.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the signal catalog to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of information about nodes to add to the signal catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodesToAdd")]
    public IReadOnlyList<Node>? NodesToAdd { get; init; }

    /// <summary>
    /// A list of information about nodes to update in the signal catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodesToUpdate")]
    public IReadOnlyList<Node>? NodesToUpdate { get; init; }

    /// <summary>
    /// A list of fullyQualifiedName of nodes to remove from the signal catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodesToRemove")]
    public IReadOnlyList<string>? NodesToRemove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSignalCatalogRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && NodesToAdd.ValueEquals(other.NodesToAdd)
            && NodesToUpdate.ValueEquals(other.NodesToUpdate)
            && NodesToRemove.ValueEquals(other.NodesToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(NodesToAdd);
        hash.AddValue(NodesToUpdate);
        hash.AddValue(NodesToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
