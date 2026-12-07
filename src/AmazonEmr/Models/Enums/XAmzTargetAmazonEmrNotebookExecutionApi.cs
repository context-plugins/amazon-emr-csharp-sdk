using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrNotebookExecutionApi>))]
public sealed class XAmzTargetAmazonEmrNotebookExecutionApi : OpenStringEnum<XAmzTargetAmazonEmrNotebookExecutionApi>
{
    private XAmzTargetAmazonEmrNotebookExecutionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrNotebookExecutionApi ElasticMapReduceDescribeNotebookExecution = new(
        "ElasticMapReduce.DescribeNotebookExecution");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDescribeNotebookExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDescribeNotebookExecution => onElasticMapReduceDescribeNotebookExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDescribeNotebookExecution, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDescribeNotebookExecution) onElasticMapReduceDescribeNotebookExecution();
        else otherwise(Value);
    }
}
