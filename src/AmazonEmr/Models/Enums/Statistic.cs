using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The statistic to apply to the metric associated with the alarm. The default is AVERAGE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Statistic>))]
public sealed class Statistic : OpenStringEnum<Statistic>
{
    private Statistic(string value) : base(value)
    {
    }

    public static readonly Statistic SampleCount = new("SAMPLE_COUNT");

    public static readonly Statistic Average = new("AVERAGE");

    public static readonly Statistic Sum = new("SUM");

    public static readonly Statistic Minimum = new("MINIMUM");

    public static readonly Statistic Maximum = new("MAXIMUM");

    public TResult Match<TResult>(Func<TResult> onSampleCount,
        Func<TResult> onAverage,
        Func<TResult> onSum,
        Func<TResult> onMinimum,
        Func<TResult> onMaximum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SampleCount => onSampleCount(),
            _ when this == Average => onAverage(),
            _ when this == Sum => onSum(),
            _ when this == Minimum => onMinimum(),
            _ when this == Maximum => onMaximum(),
            _ => otherwise(Value)
        };

    public void Match(Action onSampleCount,
        Action onAverage,
        Action onSum,
        Action onMinimum,
        Action onMaximum,
        Action<string> otherwise)
    {
        if (this == SampleCount) onSampleCount();
        else if (this == Average) onAverage();
        else if (this == Sum) onSum();
        else if (this == Minimum) onMinimum();
        else if (this == Maximum) onMaximum();
        else otherwise(Value);
    }
}
