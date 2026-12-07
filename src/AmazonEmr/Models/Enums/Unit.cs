using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The unit of measure associated with the CloudWatch metric being watched. The value specified for Unit must correspond to the units specified in the CloudWatch metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit None = new("NONE");

    public static readonly Unit Seconds = new("SECONDS");

    public static readonly Unit MicroSeconds = new("MICRO_SECONDS");

    public static readonly Unit MilliSeconds = new("MILLI_SECONDS");

    public static readonly Unit Bytes = new("BYTES");

    public static readonly Unit KiloBytes = new("KILO_BYTES");

    public static readonly Unit MegaBytes = new("MEGA_BYTES");

    public static readonly Unit GigaBytes = new("GIGA_BYTES");

    public static readonly Unit TeraBytes = new("TERA_BYTES");

    public static readonly Unit Bits = new("BITS");

    public static readonly Unit KiloBits = new("KILO_BITS");

    public static readonly Unit MegaBits = new("MEGA_BITS");

    public static readonly Unit GigaBits = new("GIGA_BITS");

    public static readonly Unit TeraBits = new("TERA_BITS");

    public static readonly Unit Percent = new("PERCENT");

    public static readonly Unit Count = new("COUNT");

    public static readonly Unit BytesPerSecond = new("BYTES_PER_SECOND");

    public static readonly Unit KiloBytesPerSecond = new("KILO_BYTES_PER_SECOND");

    public static readonly Unit MegaBytesPerSecond = new("MEGA_BYTES_PER_SECOND");

    public static readonly Unit GigaBytesPerSecond = new("GIGA_BYTES_PER_SECOND");

    public static readonly Unit TeraBytesPerSecond = new("TERA_BYTES_PER_SECOND");

    public static readonly Unit BitsPerSecond = new("BITS_PER_SECOND");

    public static readonly Unit KiloBitsPerSecond = new("KILO_BITS_PER_SECOND");

    public static readonly Unit MegaBitsPerSecond = new("MEGA_BITS_PER_SECOND");

    public static readonly Unit GigaBitsPerSecond = new("GIGA_BITS_PER_SECOND");

    public static readonly Unit TeraBitsPerSecond = new("TERA_BITS_PER_SECOND");

    public static readonly Unit CountPerSecond = new("COUNT_PER_SECOND");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onSeconds,
        Func<TResult> onMicroSeconds,
        Func<TResult> onMilliSeconds,
        Func<TResult> onBytes,
        Func<TResult> onKiloBytes,
        Func<TResult> onMegaBytes,
        Func<TResult> onGigaBytes,
        Func<TResult> onTeraBytes,
        Func<TResult> onBits,
        Func<TResult> onKiloBits,
        Func<TResult> onMegaBits,
        Func<TResult> onGigaBits,
        Func<TResult> onTeraBits,
        Func<TResult> onPercent,
        Func<TResult> onCount,
        Func<TResult> onBytesPerSecond,
        Func<TResult> onKiloBytesPerSecond,
        Func<TResult> onMegaBytesPerSecond,
        Func<TResult> onGigaBytesPerSecond,
        Func<TResult> onTeraBytesPerSecond,
        Func<TResult> onBitsPerSecond,
        Func<TResult> onKiloBitsPerSecond,
        Func<TResult> onMegaBitsPerSecond,
        Func<TResult> onGigaBitsPerSecond,
        Func<TResult> onTeraBitsPerSecond,
        Func<TResult> onCountPerSecond,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Seconds => onSeconds(),
            _ when this == MicroSeconds => onMicroSeconds(),
            _ when this == MilliSeconds => onMilliSeconds(),
            _ when this == Bytes => onBytes(),
            _ when this == KiloBytes => onKiloBytes(),
            _ when this == MegaBytes => onMegaBytes(),
            _ when this == GigaBytes => onGigaBytes(),
            _ when this == TeraBytes => onTeraBytes(),
            _ when this == Bits => onBits(),
            _ when this == KiloBits => onKiloBits(),
            _ when this == MegaBits => onMegaBits(),
            _ when this == GigaBits => onGigaBits(),
            _ when this == TeraBits => onTeraBits(),
            _ when this == Percent => onPercent(),
            _ when this == Count => onCount(),
            _ when this == BytesPerSecond => onBytesPerSecond(),
            _ when this == KiloBytesPerSecond => onKiloBytesPerSecond(),
            _ when this == MegaBytesPerSecond => onMegaBytesPerSecond(),
            _ when this == GigaBytesPerSecond => onGigaBytesPerSecond(),
            _ when this == TeraBytesPerSecond => onTeraBytesPerSecond(),
            _ when this == BitsPerSecond => onBitsPerSecond(),
            _ when this == KiloBitsPerSecond => onKiloBitsPerSecond(),
            _ when this == MegaBitsPerSecond => onMegaBitsPerSecond(),
            _ when this == GigaBitsPerSecond => onGigaBitsPerSecond(),
            _ when this == TeraBitsPerSecond => onTeraBitsPerSecond(),
            _ when this == CountPerSecond => onCountPerSecond(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onSeconds,
        Action onMicroSeconds,
        Action onMilliSeconds,
        Action onBytes,
        Action onKiloBytes,
        Action onMegaBytes,
        Action onGigaBytes,
        Action onTeraBytes,
        Action onBits,
        Action onKiloBits,
        Action onMegaBits,
        Action onGigaBits,
        Action onTeraBits,
        Action onPercent,
        Action onCount,
        Action onBytesPerSecond,
        Action onKiloBytesPerSecond,
        Action onMegaBytesPerSecond,
        Action onGigaBytesPerSecond,
        Action onTeraBytesPerSecond,
        Action onBitsPerSecond,
        Action onKiloBitsPerSecond,
        Action onMegaBitsPerSecond,
        Action onGigaBitsPerSecond,
        Action onTeraBitsPerSecond,
        Action onCountPerSecond,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Seconds) onSeconds();
        else if (this == MicroSeconds) onMicroSeconds();
        else if (this == MilliSeconds) onMilliSeconds();
        else if (this == Bytes) onBytes();
        else if (this == KiloBytes) onKiloBytes();
        else if (this == MegaBytes) onMegaBytes();
        else if (this == GigaBytes) onGigaBytes();
        else if (this == TeraBytes) onTeraBytes();
        else if (this == Bits) onBits();
        else if (this == KiloBits) onKiloBits();
        else if (this == MegaBits) onMegaBits();
        else if (this == GigaBits) onGigaBits();
        else if (this == TeraBits) onTeraBits();
        else if (this == Percent) onPercent();
        else if (this == Count) onCount();
        else if (this == BytesPerSecond) onBytesPerSecond();
        else if (this == KiloBytesPerSecond) onKiloBytesPerSecond();
        else if (this == MegaBytesPerSecond) onMegaBytesPerSecond();
        else if (this == GigaBytesPerSecond) onGigaBytesPerSecond();
        else if (this == TeraBytesPerSecond) onTeraBytesPerSecond();
        else if (this == BitsPerSecond) onBitsPerSecond();
        else if (this == KiloBitsPerSecond) onKiloBitsPerSecond();
        else if (this == MegaBitsPerSecond) onMegaBitsPerSecond();
        else if (this == GigaBitsPerSecond) onGigaBitsPerSecond();
        else if (this == TeraBitsPerSecond) onTeraBitsPerSecond();
        else if (this == CountPerSecond) onCountPerSecond();
        else otherwise(Value);
    }
}
