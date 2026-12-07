using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Applies only when CustomAmiID is used. Specifies which updates from the Amazon Linux AMI package repositories to apply automatically when the instance boots using the AMI. If omitted, the default is SECURITY, which indicates that only security updates are applied. If NONE is specified, no updates are applied, and all updates must be applied manually.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RepoUpgradeOnBootRunJobFlowInput>))]
public sealed class RepoUpgradeOnBootRunJobFlowInput : OpenStringEnum<RepoUpgradeOnBootRunJobFlowInput>
{
    private RepoUpgradeOnBootRunJobFlowInput(string value) : base(value)
    {
    }

    public static readonly RepoUpgradeOnBootRunJobFlowInput Security = new("SECURITY");

    public static readonly RepoUpgradeOnBootRunJobFlowInput None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onSecurity, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Security => onSecurity(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecurity, Action onNone, Action<string> otherwise)
    {
        if (this == Security) onSecurity();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
