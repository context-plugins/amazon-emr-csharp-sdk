using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Determines whether a custom scaling utilization performance index can be set. Possible values include ADVANCED or DEFAULT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScalingStrategy>))]
public sealed class ScalingStrategy : OpenStringEnum<ScalingStrategy>
{
    private ScalingStrategy(string value) : base(value)
    {
    }

    public static readonly ScalingStrategy Default = new("DEFAULT");

    public static readonly ScalingStrategy Advanced = new("ADVANCED");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onAdvanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Advanced => onAdvanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onAdvanced, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Advanced) onAdvanced();
        else otherwise(Value);
    }
}
