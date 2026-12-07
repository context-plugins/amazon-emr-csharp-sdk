using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the Amazon EMR Studio authenticates users with IAM or IAM Identity Center.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthModeStudio>))]
public sealed class AuthModeStudio : OpenStringEnum<AuthModeStudio>
{
    private AuthModeStudio(string value) : base(value)
    {
    }

    public static readonly AuthModeStudio Sso = new("SSO");

    public static readonly AuthModeStudio Iam = new("IAM");

    public TResult Match<TResult>(Func<TResult> onSso, Func<TResult> onIam, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sso => onSso(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onSso, Action onIam, Action<string> otherwise)
    {
        if (this == Sso) onSso();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
