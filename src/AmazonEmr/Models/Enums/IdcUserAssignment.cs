using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether IAM Identity Center user assignment is REQUIRED or OPTIONAL. If the value is set to REQUIRED, users must be explicitly assigned to the Studio application to access the Studio.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdcUserAssignment>))]
public sealed class IdcUserAssignment : OpenStringEnum<IdcUserAssignment>
{
    private IdcUserAssignment(string value) : base(value)
    {
    }

    public static readonly IdcUserAssignment Required = new("REQUIRED");

    public static readonly IdcUserAssignment Optional = new("OPTIONAL");

    public TResult Match<TResult>(Func<TResult> onRequired,
        Func<TResult> onOptional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Optional => onOptional(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onOptional, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Optional) onOptional();
        else otherwise(Value);
    }
}
