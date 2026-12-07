using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether to return session mappings for users or groups. If not specified, the results include session mapping details for both users and groups.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityTypeListStudioSessionMappingsInput>))]
public sealed class IdentityTypeListStudioSessionMappingsInput : OpenStringEnum<IdentityTypeListStudioSessionMappingsInput>
{
    private IdentityTypeListStudioSessionMappingsInput(string value) : base(value)
    {
    }

    public static readonly IdentityTypeListStudioSessionMappingsInput User = new("USER");

    public static readonly IdentityTypeListStudioSessionMappingsInput Group = new("GROUP");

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
