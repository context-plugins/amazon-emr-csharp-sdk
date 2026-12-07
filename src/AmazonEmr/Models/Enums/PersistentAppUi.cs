using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Monitoring configurations for the persistent application UI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistentAppUi>))]
public sealed class PersistentAppUi : OpenStringEnum<PersistentAppUi>
{
    private PersistentAppUi(string value) : base(value)
    {
    }

    public static readonly PersistentAppUi Enabled = new("ENABLED");

    public static readonly PersistentAppUi Disabled = new("DISABLED");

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
