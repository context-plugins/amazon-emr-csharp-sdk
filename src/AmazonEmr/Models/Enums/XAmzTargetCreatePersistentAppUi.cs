using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePersistentAppUi>))]
public sealed class XAmzTargetCreatePersistentAppUi : OpenStringEnum<XAmzTargetCreatePersistentAppUi>
{
    private XAmzTargetCreatePersistentAppUi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePersistentAppUi ElasticMapReduceCreatePersistentAppUi = new(
        "ElasticMapReduce.CreatePersistentAppUI");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceCreatePersistentAppUi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceCreatePersistentAppUi => onElasticMapReduceCreatePersistentAppUi(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceCreatePersistentAppUi, Action<string> otherwise)
    {
        if (this == ElasticMapReduceCreatePersistentAppUi) onElasticMapReduceCreatePersistentAppUi();
        else otherwise(Value);
    }
}
