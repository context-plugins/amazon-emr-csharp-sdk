using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSecurityConfiguration>))]
public sealed class XAmzTargetDescribeSecurityConfiguration : OpenStringEnum<XAmzTargetDescribeSecurityConfiguration>
{
    private XAmzTargetDescribeSecurityConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSecurityConfiguration ElasticMapReduceDescribeSecurityConfiguration = new(
        "ElasticMapReduce.DescribeSecurityConfiguration");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeSecurityConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceDescribeSecurityConfiguration => onElasticMapReduceDescribeSecurityConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeSecurityConfiguration, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeSecurityConfiguration) onElasticMapReduceDescribeSecurityConfiguration();
        else otherwise(Value);
    }
}
