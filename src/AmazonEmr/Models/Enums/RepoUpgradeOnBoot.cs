using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Applies only when CustomAmiID is used. Specifies the type of updates that the Amazon Linux AMI package repositories apply when an instance boots using the AMI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RepoUpgradeOnBoot>))]
public sealed class RepoUpgradeOnBoot : OpenStringEnum<RepoUpgradeOnBoot>
{
    private RepoUpgradeOnBoot(string value) : base(value)
    {
    }

    public static readonly RepoUpgradeOnBoot Security = new("SECURITY");

    public static readonly RepoUpgradeOnBoot None = new("NONE");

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
