using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddTags>))]
public sealed class XAmzTargetAddTags : OpenStringEnum<XAmzTargetAddTags>
{
    private XAmzTargetAddTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddTags ElasticMapReduceAddTags = new("ElasticMapReduce.AddTags");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceAddTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceAddTags => onElasticMapReduceAddTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceAddTags, Action<string> otherwise)
    {
        if (this == ElasticMapReduceAddTags) onElasticMapReduceAddTags();
        else otherwise(Value);
    }
}
