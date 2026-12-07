using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The profiler type for the persistent application user interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfilerType>))]
public sealed class ProfilerType : OpenStringEnum<ProfilerType>
{
    private ProfilerType(string value) : base(value)
    {
    }

    public static readonly ProfilerType Shs = new("SHS");

    public static readonly ProfilerType Tezui = new("TEZUI");

    public static readonly ProfilerType Yts = new("YTS");

    public TResult Match<TResult>(Func<TResult> onShs,
        Func<TResult> onTezui,
        Func<TResult> onYts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shs => onShs(),
            _ when this == Tezui => onTezui(),
            _ when this == Yts => onYts(),
            _ => otherwise(Value)
        };

    public void Match(Action onShs, Action onTezui, Action onYts, Action<string> otherwise)
    {
        if (this == Shs) onShs();
        else if (this == Tezui) onTezui();
        else if (this == Yts) onYts();
        else otherwise(Value);
    }
}
