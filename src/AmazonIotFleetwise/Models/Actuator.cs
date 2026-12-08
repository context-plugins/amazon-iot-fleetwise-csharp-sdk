using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record Actuator
{
    /// <summary>
    /// The fully qualified name of the actuator. For example, the fully qualified name of an actuator might be Vehicle.Front.Left.Door.Lock.
    /// </summary>
    [JsonPropertyName("fullyQualifiedName")]
    public required string FullyQualifiedName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specified data type of the actuator.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required DataTypeEnum DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief description of the actuator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The scientific unit for the actuator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// A list of possible values an actuator can take.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedValues")]
    public IReadOnlyList<string>? AllowedValues { get; init; }

    /// <summary>
    /// The specified possible minimum value of an actuator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min")]
    public double? Min { get; init; }

    /// <summary>
    /// The specified possible maximum value of an actuator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public double? Max { get; init; }

    /// <summary>
    /// A specified value for the actuator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedValue")]
    public string? AssignedValue { get; init; }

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

    /// <summary>
    /// The fully qualified name of the struct node for the actuator if the data type of the actuator is Struct or StructArray. For example, the struct fully qualified name of an actuator might be Vehicle.Door.LockStruct.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("structFullyQualifiedName")]
    public string? StructFullyQualifiedName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Actuator? other)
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
            && DeprecationMessage.ValueEquals(other.DeprecationMessage)
            && Comment.ValueEquals(other.Comment)
            && StructFullyQualifiedName.ValueEquals(other.StructFullyQualifiedName)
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
        hash.AddValue(DeprecationMessage);
        hash.AddValue(Comment);
        hash.AddValue(StructFullyQualifiedName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
