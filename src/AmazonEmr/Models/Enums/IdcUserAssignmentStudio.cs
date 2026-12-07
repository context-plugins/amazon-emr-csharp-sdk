using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Indicates whether the Studio has REQUIRED or OPTIONAL IAM Identity Center user assignment. If the value is set to REQUIRED, users must be explicitly assigned to the Studio application to access the Studio.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdcUserAssignmentStudio>))]
public sealed class IdcUserAssignmentStudio : OpenStringEnum<IdcUserAssignmentStudio>
{
    private IdcUserAssignmentStudio(string value) : base(value)
    {
    }

    public static readonly IdcUserAssignmentStudio Required = new("REQUIRED");

    public static readonly IdcUserAssignmentStudio Optional = new("OPTIONAL");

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
