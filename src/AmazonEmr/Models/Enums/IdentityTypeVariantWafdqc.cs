using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies whether the identity mapped to the Amazon EMR Studio is a user or a group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityTypeVariantWafdqc>))]
public sealed class IdentityTypeVariantWafdqc : OpenStringEnum<IdentityTypeVariantWafdqc>
{
    private IdentityTypeVariantWafdqc(string value) : base(value)
    {
    }

    public static readonly IdentityTypeVariantWafdqc User = new("USER");

    public static readonly IdentityTypeVariantWafdqc Group = new("GROUP");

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
