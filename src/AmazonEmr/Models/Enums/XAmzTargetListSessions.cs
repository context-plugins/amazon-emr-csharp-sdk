using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSessions>))]
public sealed class XAmzTargetListSessions : OpenStringEnum<XAmzTargetListSessions>
{
    private XAmzTargetListSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSessions ElasticMapReduceListSessions = new("ElasticMapReduce.ListSessions");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListSessions => onElasticMapReduceListSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListSessions, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListSessions) onElasticMapReduceListSessions();
        else otherwise(Value);
    }
}
