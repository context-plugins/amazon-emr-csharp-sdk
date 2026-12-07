using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The type of the job template parameter. Allowed values are: ‘STRING’, ‘NUMBER’.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Number = new("NUMBER");

    public static readonly TypeEnum String = new("STRING");

    public TResult Match<TResult>(Func<TResult> onNumber, Func<TResult> onString, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber, Action onString, Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == String) onString();
        else otherwise(Value);
    }
}
