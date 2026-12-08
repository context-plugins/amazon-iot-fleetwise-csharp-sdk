using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Models;

public record GetLoggingOptionsResponse
{
    [JsonPropertyName("cloudWatchLogDelivery")]
    public required CloudWatchLogDeliveryOptions CloudWatchLogDelivery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
