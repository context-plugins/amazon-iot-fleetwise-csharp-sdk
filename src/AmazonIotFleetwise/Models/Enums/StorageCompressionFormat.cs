using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// By default, stored data is compressed as a .gzip file. Compressed files have a reduced file size, which can optimize the cost of data storage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageCompressionFormat>))]
public sealed class StorageCompressionFormat : OpenStringEnum<StorageCompressionFormat>
{
    private StorageCompressionFormat(string value) : base(value)
    {
    }

    public static readonly StorageCompressionFormat None = new("NONE");

    public static readonly StorageCompressionFormat Gzip = new("GZIP");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onGzip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gzip => onGzip(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGzip, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gzip) onGzip();
        else otherwise(Value);
    }
}
