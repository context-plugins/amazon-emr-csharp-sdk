using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrClustersApi>))]
public sealed class XAmzTargetAmazonEmrClustersApi : OpenStringEnum<XAmzTargetAmazonEmrClustersApi>
{
    private XAmzTargetAmazonEmrClustersApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrClustersApi ElasticMapReduceDescribeCluster = new(
        "ElasticMapReduce.DescribeCluster");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeCluster => onElasticMapReduceDescribeCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeCluster, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeCluster) onElasticMapReduceDescribeCluster();
        else otherwise(Value);
    }
}
