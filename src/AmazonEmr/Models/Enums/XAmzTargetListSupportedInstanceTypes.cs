using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSupportedInstanceTypes>))]
public sealed class XAmzTargetListSupportedInstanceTypes : OpenStringEnum<XAmzTargetListSupportedInstanceTypes>
{
    private XAmzTargetListSupportedInstanceTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSupportedInstanceTypes ElasticMapReduceListSupportedInstanceTypes = new(
        "ElasticMapReduce.ListSupportedInstanceTypes");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListSupportedInstanceTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListSupportedInstanceTypes => onElasticMapReduceListSupportedInstanceTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListSupportedInstanceTypes, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListSupportedInstanceTypes) onElasticMapReduceListSupportedInstanceTypes();
        else otherwise(Value);
    }
}
