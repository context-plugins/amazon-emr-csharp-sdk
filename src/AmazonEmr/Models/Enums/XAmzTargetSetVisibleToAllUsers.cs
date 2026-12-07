using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetVisibleToAllUsers>))]
public sealed class XAmzTargetSetVisibleToAllUsers : OpenStringEnum<XAmzTargetSetVisibleToAllUsers>
{
    private XAmzTargetSetVisibleToAllUsers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetVisibleToAllUsers ElasticMapReduceSetVisibleToAllUsers = new(
        "ElasticMapReduce.SetVisibleToAllUsers");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceSetVisibleToAllUsers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceSetVisibleToAllUsers => onElasticMapReduceSetVisibleToAllUsers(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceSetVisibleToAllUsers, Action<string> otherwise)
    {
        if (this == ElasticMapReduceSetVisibleToAllUsers) onElasticMapReduceSetVisibleToAllUsers();
        else otherwise(Value);
    }
}
