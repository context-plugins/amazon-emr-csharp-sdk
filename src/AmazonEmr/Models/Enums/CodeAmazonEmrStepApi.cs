using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The programmable code for the state change reason. Note: Currently, the service provides no code for the state change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonEmrStepApi>))]
public sealed class CodeAmazonEmrStepApi : OpenStringEnum<CodeAmazonEmrStepApi>
{
    private CodeAmazonEmrStepApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonEmrStepApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action<string> otherwise)
    {
        if (this == None) onNone();
        else otherwise(Value);
    }
}
