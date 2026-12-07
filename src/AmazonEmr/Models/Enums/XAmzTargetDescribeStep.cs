using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeStep>))]
public sealed class XAmzTargetDescribeStep : OpenStringEnum<XAmzTargetDescribeStep>
{
    private XAmzTargetDescribeStep(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeStep ElasticMapReduceDescribeStep = new("ElasticMapReduce.DescribeStep");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeStep, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeStep => onElasticMapReduceDescribeStep(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeStep, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeStep) onElasticMapReduceDescribeStep();
        else otherwise(Value);
    }
}
