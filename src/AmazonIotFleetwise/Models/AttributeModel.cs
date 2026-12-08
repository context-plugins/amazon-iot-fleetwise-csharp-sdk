using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record AttributeModel
{
    /// <summary>
    /// The fully qualified name of the attribute. For example, the fully qualified name of an attribute might be Vehicle.Body.Engine.Type.
    /// </summary>
    [JsonPropertyName("fullyQualifiedName")]
    public required string FullyQualifiedName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specified data type of the attribute.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required DataTypeAttributeEnum DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The scientific unit for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// A list of possible values an attribute can be assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedValues")]
    public IReadOnlyList<string>? AllowedValues { get; init; }

    /// <summary>
    /// The specified possible minimum value of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min")]
    public double? Min { get; init; }

    /// <summary>
    /// The specified possible maximum value of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public double? Max { get; init; }

    /// <summary>
    /// A specified value for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedValue")]
    public string? AssignedValue { get; init; }

    /// <summary>
    /// The default value of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// The deprecation message for the node or the branch that was moved or deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecationMessage")]
    public string? DeprecationMessage { get; init; }

    /// <summary>
    /// A comment in addition to the description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FullyQualifiedName.ValueEquals(other.FullyQualifiedName)
            && DataType.ValueEquals(other.DataType)
            && Description.ValueEquals(other.Description)
            && Unit.ValueEquals(other.Unit)
            && AllowedValues.ValueEquals(other.AllowedValues)
            && Min.ValueEquals(other.Min)
            && Max.ValueEquals(other.Max)
            && AssignedValue.ValueEquals(other.AssignedValue)
            && DefaultValue.ValueEquals(other.DefaultValue)
            && DeprecationMessage.ValueEquals(other.DeprecationMessage)
            && Comment.ValueEquals(other.Comment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FullyQualifiedName);
        hash.AddValue(DataType);
        hash.AddValue(Description);
        hash.AddValue(Unit);
        hash.AddValue(AllowedValues);
        hash.AddValue(Min);
        hash.AddValue(Max);
        hash.AddValue(AssignedValue);
        hash.AddValue(DefaultValue);
        hash.AddValue(DeprecationMessage);
        hash.AddValue(Comment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
