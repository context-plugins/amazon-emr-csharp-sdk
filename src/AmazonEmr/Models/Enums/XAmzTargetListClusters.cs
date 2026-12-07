using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListClusters>))]
public sealed class XAmzTargetListClusters : OpenStringEnum<XAmzTargetListClusters>
{
    private XAmzTargetListClusters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListClusters ElasticMapReduceListClusters = new("ElasticMapReduce.ListClusters");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListClusters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListClusters => onElasticMapReduceListClusters(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListClusters, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListClusters) onElasticMapReduceListClusters();
        else otherwise(Value);
    }
}
