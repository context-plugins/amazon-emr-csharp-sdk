using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record CloudWatchAlarmDefinition
{
    /// <summary>
    /// Determines how the metric specified by MetricName is compared to the value specified by Threshold.
    /// </summary>
    [JsonPropertyName("ComparisonOperator")]
    public required ComparisonOperator ComparisonOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of periods, in five-minute increments, during which the alarm condition must exist before the alarm triggers automatic scaling activity. The default value is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationPeriods")]
    public int? EvaluationPeriods { get; init; }

    /// <summary>
    /// The name of the CloudWatch metric that is watched to determine an alarm condition.
    /// </summary>
    [JsonPropertyName("MetricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace for the CloudWatch metric. The default is AWS/ElasticMapReduce.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The period, in seconds, over which the statistic is applied. CloudWatch metrics for Amazon EMR are emitted every five minutes (300 seconds), so if you specify a CloudWatch metric, specify 300.
    /// </summary>
    [JsonPropertyName("Period")]
    public required int Period { get; init; }

    /// <summary>
    /// The statistic to apply to the metric associated with the alarm. The default is AVERAGE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistic")]
    public Statistic? Statistic { get; init; }

    /// <summary>
    /// The value against which the specified statistic is compared.
    /// </summary>
    [JsonPropertyName("Threshold")]
    public required double Threshold { get; init; }

    /// <summary>
    /// The unit of measure associated with the CloudWatch metric being watched. The value specified for Unit must correspond to the units specified in the CloudWatch metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public Unit? Unit { get; init; }

    /// <summary>
    /// A CloudWatch metric dimension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimensions")]
    public IReadOnlyList<MetricDimension>? Dimensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchAlarmDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && EvaluationPeriods.ValueEquals(other.EvaluationPeriods)
            && MetricName.ValueEquals(other.MetricName)
            && Namespace.ValueEquals(other.Namespace)
            && Period.ValueEquals(other.Period)
            && Statistic.ValueEquals(other.Statistic)
            && Threshold.ValueEquals(other.Threshold)
            && Unit.ValueEquals(other.Unit)
            && Dimensions.ValueEquals(other.Dimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(EvaluationPeriods);
        hash.AddValue(MetricName);
        hash.AddValue(Namespace);
        hash.AddValue(Period);
        hash.AddValue(Statistic);
        hash.AddValue(Threshold);
        hash.AddValue(Unit);
        hash.AddValue(Dimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
