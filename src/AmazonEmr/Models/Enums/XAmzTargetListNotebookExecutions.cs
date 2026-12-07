using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListNotebookExecutions>))]
public sealed class XAmzTargetListNotebookExecutions : OpenStringEnum<XAmzTargetListNotebookExecutions>
{
    private XAmzTargetListNotebookExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListNotebookExecutions ElasticMapReduceListNotebookExecutions = new(
        "ElasticMapReduce.ListNotebookExecutions");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListNotebookExecutions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListNotebookExecutions => onElasticMapReduceListNotebookExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListNotebookExecutions, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListNotebookExecutions) onElasticMapReduceListNotebookExecutions();
        else otherwise(Value);
    }
}
