using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeStudio>))]
public sealed class XAmzTargetDescribeStudio : OpenStringEnum<XAmzTargetDescribeStudio>
{
    private XAmzTargetDescribeStudio(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeStudio ElasticMapReduceDescribeStudio = new(
        "ElasticMapReduce.DescribeStudio");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeStudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeStudio => onElasticMapReduceDescribeStudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeStudio, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeStudio) onElasticMapReduceDescribeStudio();
        else otherwise(Value);
    }
}
