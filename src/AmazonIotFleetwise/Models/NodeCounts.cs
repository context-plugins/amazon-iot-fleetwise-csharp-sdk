using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record NodeCounts
{
    /// <summary>
    /// The total number of nodes in a vehicle network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalNodes")]
    public int? TotalNodes { get; init; }

    /// <summary>
    /// The total number of nodes in a vehicle network that represent branches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalBranches")]
    public int? TotalBranches { get; init; }

    /// <summary>
    /// The total number of nodes in a vehicle network that represent sensors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalSensors")]
    public int? TotalSensors { get; init; }

    /// <summary>
    /// The total number of nodes in a vehicle network that represent attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalAttributes")]
    public int? TotalAttributes { get; init; }

    /// <summary>
    /// The total number of nodes in a vehicle network that represent actuators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActuators")]
    public int? TotalActuators { get; init; }

    /// <summary>
    /// The total structure for the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalStructs")]
    public int? TotalStructs { get; init; }

    /// <summary>
    /// The total properties for the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalProperties")]
    public int? TotalProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
