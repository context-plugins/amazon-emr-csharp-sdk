using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Determines whether Amazon Web Services can retain logs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowAwsToRetainLogs>))]
public sealed class AllowAwsToRetainLogs : OpenStringEnum<AllowAwsToRetainLogs>
{
    private AllowAwsToRetainLogs(string value) : base(value)
    {
    }

    public static readonly AllowAwsToRetainLogs Enabled = new("ENABLED");

    public static readonly AllowAwsToRetainLogs Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
