using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The specified data type of the attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeAttributeEnum>))]
public sealed class DataTypeAttributeEnum : OpenStringEnum<DataTypeAttributeEnum>
{
    private DataTypeAttributeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeAttributeEnum Int8 = new("INT8");

    public static readonly DataTypeAttributeEnum Uint8 = new("UINT8");

    public static readonly DataTypeAttributeEnum Int16 = new("INT16");

    public static readonly DataTypeAttributeEnum Uint16 = new("UINT16");

    public static readonly DataTypeAttributeEnum Int32 = new("INT32");

    public static readonly DataTypeAttributeEnum Uint32 = new("UINT32");

    public static readonly DataTypeAttributeEnum Int64 = new("INT64");

    public static readonly DataTypeAttributeEnum Uint64 = new("UINT64");

    public static readonly DataTypeAttributeEnum Boolean = new("BOOLEAN");

    public static readonly DataTypeAttributeEnum Float = new("FLOAT");

    public static readonly DataTypeAttributeEnum Double = new("DOUBLE");

    public static readonly DataTypeAttributeEnum String = new("STRING");

    public static readonly DataTypeAttributeEnum UnixTimestamp = new("UNIX_TIMESTAMP");

    public static readonly DataTypeAttributeEnum Int8Array = new("INT8_ARRAY");

    public static readonly DataTypeAttributeEnum Uint8Array = new("UINT8_ARRAY");

    public static readonly DataTypeAttributeEnum Int16Array = new("INT16_ARRAY");

    public static readonly DataTypeAttributeEnum Uint16Array = new("UINT16_ARRAY");

    public static readonly DataTypeAttributeEnum Int32Array = new("INT32_ARRAY");

    public static readonly DataTypeAttributeEnum Uint32Array = new("UINT32_ARRAY");

    public static readonly DataTypeAttributeEnum Int64Array = new("INT64_ARRAY");

    public static readonly DataTypeAttributeEnum Uint64Array = new("UINT64_ARRAY");

    public static readonly DataTypeAttributeEnum BooleanArray = new("BOOLEAN_ARRAY");

    public static readonly DataTypeAttributeEnum FloatArray = new("FLOAT_ARRAY");

    public static readonly DataTypeAttributeEnum DoubleArray = new("DOUBLE_ARRAY");

    public static readonly DataTypeAttributeEnum StringArray = new("STRING_ARRAY");

    public static readonly DataTypeAttributeEnum UnixTimestampArray = new("UNIX_TIMESTAMP_ARRAY");

    public static readonly DataTypeAttributeEnum Unknown = new("UNKNOWN");

    public static readonly DataTypeAttributeEnum Struct = new("STRUCT");

    public static readonly DataTypeAttributeEnum StructArray = new("STRUCT_ARRAY");

    public TResult Match<TResult>(Func<TResult> onInt8,
        Func<TResult> onUint8,
        Func<TResult> onInt16,
        Func<TResult> onUint16,
        Func<TResult> onInt32,
        Func<TResult> onUint32,
        Func<TResult> onInt64,
        Func<TResult> onUint64,
        Func<TResult> onBoolean,
        Func<TResult> onFloat,
        Func<TResult> onDouble,
        Func<TResult> onString,
        Func<TResult> onUnixTimestamp,
        Func<TResult> onInt8Array,
        Func<TResult> onUint8Array,
        Func<TResult> onInt16Array,
        Func<TResult> onUint16Array,
        Func<TResult> onInt32Array,
        Func<TResult> onUint32Array,
        Func<TResult> onInt64Array,
        Func<TResult> onUint64Array,
        Func<TResult> onBooleanArray,
        Func<TResult> onFloatArray,
        Func<TResult> onDoubleArray,
        Func<TResult> onStringArray,
        Func<TResult> onUnixTimestampArray,
        Func<TResult> onUnknown,
        Func<TResult> onStruct,
        Func<TResult> onStructArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Int8 => onInt8(),
            _ when this == Uint8 => onUint8(),
            _ when this == Int16 => onInt16(),
            _ when this == Uint16 => onUint16(),
            _ when this == Int32 => onInt32(),
            _ when this == Uint32 => onUint32(),
            _ when this == Int64 => onInt64(),
            _ when this == Uint64 => onUint64(),
            _ when this == Boolean => onBoolean(),
            _ when this == Float => onFloat(),
            _ when this == Double => onDouble(),
            _ when this == String => onString(),
            _ when this == UnixTimestamp => onUnixTimestamp(),
            _ when this == Int8Array => onInt8Array(),
            _ when this == Uint8Array => onUint8Array(),
            _ when this == Int16Array => onInt16Array(),
            _ when this == Uint16Array => onUint16Array(),
            _ when this == Int32Array => onInt32Array(),
            _ when this == Uint32Array => onUint32Array(),
            _ when this == Int64Array => onInt64Array(),
            _ when this == Uint64Array => onUint64Array(),
            _ when this == BooleanArray => onBooleanArray(),
            _ when this == FloatArray => onFloatArray(),
            _ when this == DoubleArray => onDoubleArray(),
            _ when this == StringArray => onStringArray(),
            _ when this == UnixTimestampArray => onUnixTimestampArray(),
            _ when this == Unknown => onUnknown(),
            _ when this == Struct => onStruct(),
            _ when this == StructArray => onStructArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onInt8,
        Action onUint8,
        Action onInt16,
        Action onUint16,
        Action onInt32,
        Action onUint32,
        Action onInt64,
        Action onUint64,
        Action onBoolean,
        Action onFloat,
        Action onDouble,
        Action onString,
        Action onUnixTimestamp,
        Action onInt8Array,
        Action onUint8Array,
        Action onInt16Array,
        Action onUint16Array,
        Action onInt32Array,
        Action onUint32Array,
        Action onInt64Array,
        Action onUint64Array,
        Action onBooleanArray,
        Action onFloatArray,
        Action onDoubleArray,
        Action onStringArray,
        Action onUnixTimestampArray,
        Action onUnknown,
        Action onStruct,
        Action onStructArray,
        Action<string> otherwise)
    {
        if (this == Int8) onInt8();
        else if (this == Uint8) onUint8();
        else if (this == Int16) onInt16();
        else if (this == Uint16) onUint16();
        else if (this == Int32) onInt32();
        else if (this == Uint32) onUint32();
        else if (this == Int64) onInt64();
        else if (this == Uint64) onUint64();
        else if (this == Boolean) onBoolean();
        else if (this == Float) onFloat();
        else if (this == Double) onDouble();
        else if (this == String) onString();
        else if (this == UnixTimestamp) onUnixTimestamp();
        else if (this == Int8Array) onInt8Array();
        else if (this == Uint8Array) onUint8Array();
        else if (this == Int16Array) onInt16Array();
        else if (this == Uint16Array) onUint16Array();
        else if (this == Int32Array) onInt32Array();
        else if (this == Uint32Array) onUint32Array();
        else if (this == Int64Array) onInt64Array();
        else if (this == Uint64Array) onUint64Array();
        else if (this == BooleanArray) onBooleanArray();
        else if (this == FloatArray) onFloatArray();
        else if (this == DoubleArray) onDoubleArray();
        else if (this == StringArray) onStringArray();
        else if (this == UnixTimestampArray) onUnixTimestampArray();
        else if (this == Unknown) onUnknown();
        else if (this == Struct) onStruct();
        else if (this == StructArray) onStructArray();
        else otherwise(Value);
    }
}
