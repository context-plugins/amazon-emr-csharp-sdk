using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The way in which Amazon EC2 instances are added (if ScalingAdjustment is a positive number) or terminated (if ScalingAdjustment is a negative number) each time the scaling activity is triggered. CHANGE_IN_CAPACITY is the default. CHANGE_IN_CAPACITY indicates that the Amazon EC2 instance count increments or decrements by ScalingAdjustment, which should be expressed as an integer. PERCENT_CHANGE_IN_CAPACITY indicates the instance count increments or decrements by the percentage specified by ScalingAdjustment, which should be expressed as an integer. For example, 20 indicates an increase in 20% i
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdjustmentType>))]
public sealed class AdjustmentType : OpenStringEnum<AdjustmentType>
{
    private AdjustmentType(string value) : base(value)
    {
    }

    public static readonly AdjustmentType ChangeInCapacity = new("CHANGE_IN_CAPACITY");

    public static readonly AdjustmentType PercentChangeInCapacity = new("PERCENT_CHANGE_IN_CAPACITY");

    public static readonly AdjustmentType ExactCapacity = new("EXACT_CAPACITY");

    public TResult Match<TResult>(Func<TResult> onChangeInCapacity,
        Func<TResult> onPercentChangeInCapacity,
        Func<TResult> onExactCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChangeInCapacity => onChangeInCapacity(),
            _ when this == PercentChangeInCapacity => onPercentChangeInCapacity(),
            _ when this == ExactCapacity => onExactCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onChangeInCapacity,
        Action onPercentChangeInCapacity,
        Action onExactCapacity,
        Action<string> otherwise)
    {
        if (this == ChangeInCapacity) onChangeInCapacity();
        else if (this == PercentChangeInCapacity) onPercentChangeInCapacity();
        else if (this == ExactCapacity) onExactCapacity();
        else otherwise(Value);
    }
}
