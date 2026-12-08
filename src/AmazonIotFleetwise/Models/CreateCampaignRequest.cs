using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Extensions;
using AmazonIotFleetwise.Core.Models;
using AmazonIotFleetwise.Models.Enums;

namespace AmazonIotFleetwise.Models;

public record CreateCampaignRequest
{
    /// <summary>
    /// The name of the campaign to create.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description of the campaign to help identify its purpose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the signal catalog to associate with the campaign.
    /// </summary>
    [JsonPropertyName("signalCatalogArn")]
    public required string SignalCatalogArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the vehicle or fleet to deploy a campaign to.
    /// </summary>
    [JsonPropertyName("targetArn")]
    public required string TargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time, in milliseconds, to deliver a campaign after it was approved. If it's not specified, 0 is used. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the campaign expires, in seconds since epoch (January 1, 1970 at midnight UTC time). Vehicle data isn't collected after the campaign expires. Default: 253402214400 (December 31, 9999, 00:00:00 UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiryTime")]
    public DateTimeOffset? ExpiryTime { get; init; }

    /// <summary>
    /// How long (in milliseconds) to collect raw data after a triggering event initiates the collection. If it's not specified, 0 is used. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postTriggerCollectionDuration")]
    public int? PostTriggerCollectionDuration { get; init; }

    /// <summary>
    /// Option for a vehicle to send diagnostic trouble codes to Amazon Web Services IoT FleetWise. If you want to send diagnostic trouble codes, use SEND_ACTIVE_DTCS. If it's not specified, OFF is used. Default: OFF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("diagnosticsMode")]
    public DiagnosticsMode? DiagnosticsMode { get; init; }

    /// <summary>
    /// Determines whether to store collected data after a vehicle lost a connection with the cloud. After a connection is re-established, the data is automatically forwarded to Amazon Web Services IoT FleetWise. If you want to store collected data when a vehicle loses connection with the cloud, use TO_DISK. If it's not specified, OFF is used. Default: OFF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spoolingMode")]
    public SpoolingMode? SpoolingMode { get; init; }

    /// <summary>
    /// Determines whether to compress signals before transmitting data to Amazon Web Services IoT FleetWise. If you don't want to compress the signals, use OFF. If it's not specified, SNAPPY is used. Default: SNAPPY
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compression")]
    public Compression? Compression { get; init; }

    /// <summary>
    /// A number indicating the priority of one campaign over another campaign for a certain vehicle or fleet. A campaign with the lowest value is deployed to vehicles before any other campaigns. If it's not specified, 0 is used. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// A list of information about signals to collect. If you upload a signal as a condition in a data partition for a campaign, then those same signals must be included in signalsToCollect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalsToCollect")]
    public IReadOnlyList<SignalInformation>? SignalsToCollect { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("collectionScheme")]
    public required CollectionScheme CollectionScheme
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of vehicle attributes to associate with a campaign. Enrich the data with specified vehicle attributes. For example, add make and model to the campaign, and Amazon Web Services IoT FleetWise will associate the data with those attributes as dimensions in Amazon Timestream. You can then query the data against make and model. Default: An empty array
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataExtraDimensions")]
    public IReadOnlyList<string>? DataExtraDimensions { get; init; }

    /// <summary>
    /// Metadata that can be used to manage the campaign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The destination where the campaign sends data. You can send data to an MQTT topic, or store it in Amazon S3 or Amazon Timestream. MQTT is the publish/subscribe messaging protocol used by Amazon Web Services IoT to communicate with your devices. Amazon S3 optimizes the cost of data storage and provides additional mechanisms to use vehicle data, such as data lakes, centralized data storage, data processing pipelines, and analytics. Amazon Web Services IoT FleetWise supports at-least-once file delivery to S3. Your vehicle data is stored on multiple Amazon Web Services IoT FleetWise servers for re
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
    /// A list of information about signals to fetch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signalsToFetch")]
    public IReadOnlyList<SignalFetchInformation>? SignalsToFetch { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCampaignRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SignalCatalogArn.ValueEquals(other.SignalCatalogArn)
            && TargetArn.ValueEquals(other.TargetArn)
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
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Description);
        hash.AddValue(SignalCatalogArn);
        hash.AddValue(TargetArn);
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
        hash.AddValue(Tags);
        hash.AddValue(DataDestinationConfigs);
        hash.AddValue(DataPartitions);
        hash.AddValue(SignalsToFetch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
