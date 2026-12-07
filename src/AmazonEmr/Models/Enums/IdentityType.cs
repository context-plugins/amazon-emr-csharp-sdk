using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the identity to map to the Amazon EMR Studio is a user or a group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityType>))]
public sealed class IdentityType : OpenStringEnum<IdentityType>
{
    private IdentityType(string value) : base(value)
    {
    }

    public static readonly IdentityType User = new("USER");

    public static readonly IdentityType Group = new("GROUP");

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
