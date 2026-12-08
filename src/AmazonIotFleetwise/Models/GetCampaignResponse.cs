using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record GetCampaignResponse
{
    /// <summary>
    /// The name of the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The description of the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of a signal catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalCatalogArn")]
    public string? SignalCatalogArn { get; init; }

    /// <summary>
    /// The ARN of the vehicle or the fleet targeted by the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The state of the campaign. The status can be one of: CREATING, WAITING_FOR_APPROVAL, RUNNING, and SUSPENDED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetCampaignResponse? Status { get; init; }

    /// <summary>
    /// The time, in milliseconds, to deliver a campaign after it was approved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the campaign expires, in seconds since epoch (January 1, 1970 at midnight UTC time). Vehicle data won't be collected after the campaign expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiryTime")]
    public DateTimeOffset? ExpiryTime { get; init; }

    /// <summary>
    /// How long (in seconds) to collect raw data after a triggering event initiates the collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postTriggerCollectionDuration")]
    public int? PostTriggerCollectionDuration { get; init; }

    /// <summary>
    /// Option for a vehicle to send diagnostic trouble codes to Amazon Web Services IoT FleetWise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diagnosticsMode")]
    public DiagnosticsModeGetCampaignResponse? DiagnosticsMode { get; init; }

    /// <summary>
    /// Whether to store collected data after a vehicle lost a connection with the cloud. After a connection is re-established, the data is automatically forwarded to Amazon Web Services IoT FleetWise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spoolingMode")]
    public SpoolingModeGetCampaignResponse? SpoolingMode { get; init; }

    /// <summary>
    /// Whether to compress signals before transmitting data to Amazon Web Services IoT FleetWise. If OFF is specified, the signals aren't compressed. If it's not specified, SNAPPY is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compression")]
    public CompressionGetCampaignResponse? Compression { get; init; }

    /// <summary>
    /// A number indicating the priority of one campaign over another campaign for a certain vehicle or fleet. A campaign with the lowest value is deployed to vehicles before any other campaigns.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Information about a list of signals to collect data on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalsToCollect")]
    public IReadOnlyList<SignalInformation>? SignalsToCollect { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionScheme")]
    public CollectionScheme? CollectionScheme { get; init; }

    /// <summary>
    /// A list of vehicle attributes associated with the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataExtraDimensions")]
    public IReadOnlyList<string>? DataExtraDimensions { get; init; }

    /// <summary>
    /// The time the campaign was created in seconds since epoch (January 1, 1970 at midnight UTC time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The last time the campaign was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModificationTime")]
    public DateTimeOffset? LastModificationTime { get; init; }

    /// <summary>
    /// The destination where the campaign sends data. You can send data to an MQTT topic, or store it in Amazon S3 or Amazon Timestream. MQTT is the publish/subscribe messaging protocol used by Amazon Web Services IoT to communicate with your devices. Amazon S3 optimizes the cost of data storage and provides additional mechanisms to use vehicle data, such as data lakes, centralized data storage, data processing pipelines, and analytics. You can use Amazon Timestream to access and analyze time series data, and Timestream to query vehicle data so that you can identify trends and patterns.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataDestinationConfigs")]
    public IReadOnlyList<DataDestinationConfig>? DataDestinationConfigs { get; init; }

    /// <summary>
    /// The data partitions associated with the signals collected from the vehicle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPartitions")]
    public IReadOnlyList<DataPartition>? DataPartitions { get; init; }

    /// <summary>
    /// Information about a list of signals to fetch data from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalsToFetch")]
    public IReadOnlyList<SignalFetchInformation>? SignalsToFetch { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCampaignResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Description.ValueEquals(other.Description)
            && SignalCatalogArn.ValueEquals(other.SignalCatalogArn)
            && TargetArn.ValueEquals(other.TargetArn)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && ExpiryTime.ValueEquals(other.ExpiryTime)
            && PostTriggerCollectionDuration.ValueEquals(other.PostTriggerCollectionDuration)
            && DiagnosticsMode.ValueEquals(other.DiagnosticsMode)
            && SpoolingMode.ValueEquals(other.SpoolingMode)
            && Compression.ValueEquals(other.Compression)
            && Priority.ValueEquals(other.Priority)
            && SignalsToCollect.ValueEquals(other.SignalsToCollect)
            && CollectionScheme.ValueEquals(other.CollectionScheme)
            && DataExtraDimensions.ValueEquals(other.DataExtraDimensions)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModificationTime.ValueEquals(other.LastModificationTime)
            && DataDestinationConfigs.ValueEquals(other.DataDestinationConfigs)
            && DataPartitions.ValueEquals(other.DataPartitions)
            && SignalsToFetch.ValueEquals(other.SignalsToFetch)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(Description);
        hash.AddValue(SignalCatalogArn);
        hash.AddValue(TargetArn);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(ExpiryTime);
        hash.AddValue(PostTriggerCollectionDuration);
        hash.AddValue(DiagnosticsMode);
        hash.AddValue(SpoolingMode);
        hash.AddValue(Compression);
        hash.AddValue(Priority);
        hash.AddValue(SignalsToCollect);
        hash.AddValue(CollectionScheme);
        hash.AddValue(DataExtraDimensions);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModificationTime);
        hash.AddValue(DataDestinationConfigs);
        hash.AddValue(DataPartitions);
        hash.AddValue(SignalsToFetch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
