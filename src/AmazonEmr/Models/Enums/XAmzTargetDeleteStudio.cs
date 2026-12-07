using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteStudio>))]
public sealed class XAmzTargetDeleteStudio : OpenStringEnum<XAmzTargetDeleteStudio>
{
    private XAmzTargetDeleteStudio(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteStudio ElasticMapReduceDeleteStudio = new("ElasticMapReduce.DeleteStudio");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDeleteStudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDeleteStudio => onElasticMapReduceDeleteStudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDeleteStudio, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDeleteStudio) onElasticMapReduceDeleteStudio();
        else otherwise(Value);
    }
}
