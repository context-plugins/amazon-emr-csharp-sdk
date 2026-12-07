using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The persistent application user interface type associated with the presigned URL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistentAppUiType>))]
public sealed class PersistentAppUiType : OpenStringEnum<PersistentAppUiType>
{
    private PersistentAppUiType(string value) : base(value)
    {
    }

    public static readonly PersistentAppUiType Shs = new("SHS");

    public static readonly PersistentAppUiType Tez = new("TEZ");

    public static readonly PersistentAppUiType Yts = new("YTS");

    public TResult Match<TResult>(Func<TResult> onShs,
        Func<TResult> onTez,
        Func<TResult> onYts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shs => onShs(),
            _ when this == Tez => onTez(),
            _ when this == Yts => onYts(),
            _ => otherwise(Value)
        };

    public void Match(Action onShs, Action onTez, Action onYts, Action<string> otherwise)
    {
        if (this == Shs) onShs();
        else if (this == Tez) onTez();
        else if (this == Yts) onYts();
        else otherwise(Value);
    }
}
