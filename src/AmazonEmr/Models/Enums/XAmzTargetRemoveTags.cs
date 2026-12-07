using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTags>))]
public sealed class XAmzTargetRemoveTags : OpenStringEnum<XAmzTargetRemoveTags>
{
    private XAmzTargetRemoveTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTags ElasticMapReduceRemoveTags = new("ElasticMapReduce.RemoveTags");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceRemoveTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceRemoveTags => onElasticMapReduceRemoveTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceRemoveTags, Action<string> otherwise)
    {
        if (this == ElasticMapReduceRemoveTags) onElasticMapReduceRemoveTags();
        else otherwise(Value);
    }
}
