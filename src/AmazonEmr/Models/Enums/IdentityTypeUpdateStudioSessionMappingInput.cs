using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the identity to update is a user or a group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityTypeUpdateStudioSessionMappingInput>))]
public sealed class IdentityTypeUpdateStudioSessionMappingInput : OpenStringEnum<IdentityTypeUpdateStudioSessionMappingInput>
{
    private IdentityTypeUpdateStudioSessionMappingInput(string value) : base(value)
    {
    }

    public static readonly IdentityTypeUpdateStudioSessionMappingInput User = new("USER");

    public static readonly IdentityTypeUpdateStudioSessionMappingInput Group = new("GROUP");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
