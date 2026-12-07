using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PersistentAppUiTypeList>))]
public sealed class PersistentAppUiTypeList : OpenStringEnum<PersistentAppUiTypeList>
{
    private PersistentAppUiTypeList(string value) : base(value)
    {
    }

    public static readonly PersistentAppUiTypeList Shs = new("SHS");

    public static readonly PersistentAppUiTypeList Tez = new("TEZ");

    public static readonly PersistentAppUiTypeList Yts = new("YTS");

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
