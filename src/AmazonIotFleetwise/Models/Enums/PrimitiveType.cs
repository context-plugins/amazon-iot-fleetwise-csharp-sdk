using System;
using System.Text.Json.Serialization;
using AmazonIotFleetwise.Core.Enum;

namespace AmazonIotFleetwise.Models.Enums;

/// <summary>
/// The primitive type (integer, floating point, boolean, etc.) for the ROS 2 primitive message definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrimitiveType>))]
public sealed class PrimitiveType : OpenStringEnum<PrimitiveType>
{
    private PrimitiveType(string value) : base(value)
    {
    }

    public static readonly PrimitiveType Bool = new("BOOL");

    public static readonly PrimitiveType Byte = new("BYTE");

    public static readonly PrimitiveType Char = new("CHAR");

    public static readonly PrimitiveType Float32 = new("FLOAT32");

    public static readonly PrimitiveType Float64 = new("FLOAT64");

    public static readonly PrimitiveType Int8 = new("INT8");

    public static readonly PrimitiveType Uint8 = new("UINT8");

    public static readonly PrimitiveType Int16 = new("INT16");

    public static readonly PrimitiveType Uint16 = new("UINT16");

    public static readonly PrimitiveType Int32 = new("INT32");

    public static readonly PrimitiveType Uint32 = new("UINT32");

    public static readonly PrimitiveType Int64 = new("INT64");

    public static readonly PrimitiveType Uint64 = new("UINT64");

    public static readonly PrimitiveType String = new("STRING");

    public static readonly PrimitiveType Wstring = new("WSTRING");

    public TResult Match<TResult>(Func<TResult> onBool,
        Func<TResult> onByte,
        Func<TResult> onChar,
        Func<TResult> onFloat32,
        Func<TResult> onFloat64,
        Func<TResult> onInt8,
        Func<TResult> onUint8,
        Func<TResult> onInt16,
        Func<TResult> onUint16,
        Func<TResult> onInt32,
        Func<TResult> onUint32,
        Func<TResult> onInt64,
        Func<TResult> onUint64,
        Func<TResult> onString,
        Func<TResult> onWstring,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bool => onBool(),
            _ when this == Byte => onByte(),
            _ when this == Char => onChar(),
            _ when this == Float32 => onFloat32(),
            _ when this == Float64 => onFloat64(),
            _ when this == Int8 => onInt8(),
            _ when this == Uint8 => onUint8(),
            _ when this == Int16 => onInt16(),
            _ when this == Uint16 => onUint16(),
            _ when this == Int32 => onInt32(),
            _ when this == Uint32 => onUint32(),
            _ when this == Int64 => onInt64(),
            _ when this == Uint64 => onUint64(),
            _ when this == String => onString(),
            _ when this == Wstring => onWstring(),
            _ => otherwise(Value)
        };

    public void Match(Action onBool,
        Action onByte,
        Action onChar,
        Action onFloat32,
        Action onFloat64,
        Action onInt8,
        Action onUint8,
        Action onInt16,
        Action onUint16,
        Action onInt32,
        Action onUint32,
        Action onInt64,
        Action onUint64,
        Action onString,
        Action onWstring,
        Action<string> otherwise)
    {
        if (this == Bool) onBool();
        else if (this == Byte) onByte();
        else if (this == Char) onChar();
        else if (this == Float32) onFloat32();
        else if (this == Float64) onFloat64();
        else if (this == Int8) onInt8();
        else if (this == Uint8) onUint8();
        else if (this == Int16) onInt16();
        else if (this == Uint16) onUint16();
        else if (this == Int32) onInt32();
        else if (this == Uint32) onUint32();
        else if (this == Int64) onInt64();
        else if (this == Uint64) onUint64();
        else if (this == String) onString();
        else if (this == Wstring) onWstring();
        else otherwise(Value);
    }
}
