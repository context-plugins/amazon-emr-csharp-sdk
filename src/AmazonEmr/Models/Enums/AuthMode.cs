using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the Studio authenticates users using IAM or IAM Identity Center.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthMode>))]
public sealed class AuthMode : OpenStringEnum<AuthMode>
{
    private AuthMode(string value) : base(value)
    {
    }

    public static readonly AuthMode Sso = new("SSO");

    public static readonly AuthMode Iam = new("IAM");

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
