using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReleaseLabel>))]
public sealed class XAmzTargetDescribeReleaseLabel : OpenStringEnum<XAmzTargetDescribeReleaseLabel>
{
    private XAmzTargetDescribeReleaseLabel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReleaseLabel ElasticMapReduceDescribeReleaseLabel = new(
        "ElasticMapReduce.DescribeReleaseLabel");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeReleaseLabel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeReleaseLabel => onElasticMapReduceDescribeReleaseLabel(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeReleaseLabel, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeReleaseLabel) onElasticMapReduceDescribeReleaseLabel();
        else otherwise(Value);
    }
}
