using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeJobFlows>))]
public sealed class XAmzTargetDescribeJobFlows : OpenStringEnum<XAmzTargetDescribeJobFlows>
{
    private XAmzTargetDescribeJobFlows(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeJobFlows ElasticMapReduceDescribeJobFlows = new(
        "ElasticMapReduce.DescribeJobFlows");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeJobFlows, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeJobFlows => onElasticMapReduceDescribeJobFlows(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeJobFlows, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeJobFlows) onElasticMapReduceDescribeJobFlows();
        else otherwise(Value);
    }
}
