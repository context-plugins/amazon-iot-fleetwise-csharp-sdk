using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// When you set the listResponseScope parameter to METADATA_ONLY, the list response includes: model manifest name, Amazon Resource Name (ARN), creation time, and last modification time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ListResponseScopeListModelManifestsRequest>))]
public sealed class ListResponseScopeListModelManifestsRequest : OpenStringEnum<ListResponseScopeListModelManifestsRequest>
{
    private ListResponseScopeListModelManifestsRequest(string value) : base(value)
    {
    }

    public static readonly ListResponseScopeListModelManifestsRequest MetadataOnly = new("METADATA_ONLY");

    public TResult Match<TResult>(Func<TResult> onMetadataOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetadataOnly => onMetadataOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetadataOnly, Action<string> otherwise)
    {
        if (this == MetadataOnly) onMetadataOnly();
        else otherwise(Value);
    }
}
