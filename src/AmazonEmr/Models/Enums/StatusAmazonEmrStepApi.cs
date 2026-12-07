using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The status of a CancelSteps Request. The value may be SUBMITTED or FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonEmrStepApi>))]
public sealed class StatusAmazonEmrStepApi : OpenStringEnum<StatusAmazonEmrStepApi>
{
    private StatusAmazonEmrStepApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonEmrStepApi Submitted = new("SUBMITTED");

    public static readonly StatusAmazonEmrStepApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSubmitted, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted, Action onFailed, Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
