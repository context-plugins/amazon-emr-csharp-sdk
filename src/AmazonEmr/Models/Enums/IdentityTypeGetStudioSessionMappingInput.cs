using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the identity to fetch is a user or a group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityTypeGetStudioSessionMappingInput>))]
public sealed class IdentityTypeGetStudioSessionMappingInput : OpenStringEnum<IdentityTypeGetStudioSessionMappingInput>
{
    private IdentityTypeGetStudioSessionMappingInput(string value) : base(value)
    {
    }

    public static readonly IdentityTypeGetStudioSessionMappingInput User = new("USER");

    public static readonly IdentityTypeGetStudioSessionMappingInput Group = new("GROUP");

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
