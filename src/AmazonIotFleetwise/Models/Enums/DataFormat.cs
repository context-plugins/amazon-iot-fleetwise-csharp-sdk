using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// Specify the format that files are saved in the Amazon S3 bucket. You can save files in an Apache Parquet or JSON format. Parquet - Store data in a columnar storage file format. Parquet is optimal for fast data retrieval and can reduce costs. This option is selected by default. JSON - Store data in a standard text-based JSON file format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataFormat>))]
public sealed class DataFormat : OpenStringEnum<DataFormat>
{
    private DataFormat(string value) : base(value)
    {
    }

    public static readonly DataFormat Json = new("JSON");

    public static readonly DataFormat Parquet = new("PARQUET");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onParquet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onParquet, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
