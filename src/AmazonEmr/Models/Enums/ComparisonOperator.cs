using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Determines how the metric specified by MetricName is compared to the value specified by Threshold.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperator>))]
public sealed class ComparisonOperator : OpenStringEnum<ComparisonOperator>
{
    private ComparisonOperator(string value) : base(value)
    {
    }

    public static readonly ComparisonOperator GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly ComparisonOperator GreaterThan = new("GREATER_THAN");

    public static readonly ComparisonOperator LessThan = new("LESS_THAN");

    public static readonly ComparisonOperator LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public TResult Match<TResult>(Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanOrEqual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThanOrEqual,
        Action onGreaterThan,
        Action onLessThan,
        Action onLessThanOrEqual,
        Action<string> otherwise)
    {
        if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else otherwise(Value);
    }
}
