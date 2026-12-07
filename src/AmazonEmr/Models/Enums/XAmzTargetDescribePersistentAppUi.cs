using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePersistentAppUi>))]
public sealed class XAmzTargetDescribePersistentAppUi : OpenStringEnum<XAmzTargetDescribePersistentAppUi>
{
    private XAmzTargetDescribePersistentAppUi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePersistentAppUi ElasticMapReduceDescribePersistentAppUi = new(
        "ElasticMapReduce.DescribePersistentAppUI");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribePersistentAppUi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribePersistentAppUi => onElasticMapReduceDescribePersistentAppUi(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribePersistentAppUi, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribePersistentAppUi) onElasticMapReduceDescribePersistentAppUi();
        else otherwise(Value);
    }
}
