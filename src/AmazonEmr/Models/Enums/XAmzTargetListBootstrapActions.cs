using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListBootstrapActions>))]
public sealed class XAmzTargetListBootstrapActions : OpenStringEnum<XAmzTargetListBootstrapActions>
{
    private XAmzTargetListBootstrapActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListBootstrapActions ElasticMapReduceListBootstrapActions = new(
        "ElasticMapReduce.ListBootstrapActions");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListBootstrapActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListBootstrapActions => onElasticMapReduceListBootstrapActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListBootstrapActions, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListBootstrapActions) onElasticMapReduceListBootstrapActions();
        else otherwise(Value);
    }
}
