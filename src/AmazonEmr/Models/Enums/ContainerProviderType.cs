using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContainerProviderType>))]
public sealed class ContainerProviderType : OpenStringEnum<ContainerProviderType>
{
    private ContainerProviderType(string value) : base(value)
    {
    }

    public static readonly ContainerProviderType Eks = new("EKS");

    public TResult Match<TResult>(Func<TResult> onEks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eks => onEks(),
            _ => otherwise(Value)
        };

    public void Match(Action onEks, Action<string> otherwise)
    {
        if (this == Eks) onEks();
        else otherwise(Value);
    }
}
