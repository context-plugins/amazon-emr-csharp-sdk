using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The type of execution engine. A value of EMR specifies an Amazon EMR cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonEmrNotebookExecutionApi>))]
public sealed class TypeAmazonEmrNotebookExecutionApi : OpenStringEnum<TypeAmazonEmrNotebookExecutionApi>
{
    private TypeAmazonEmrNotebookExecutionApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonEmrNotebookExecutionApi Emr = new("EMR");

    public TResult Match<TResult>(Func<TResult> onEmr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Emr => onEmr(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmr, Action<string> otherwise)
    {
        if (this == Emr) onEmr();
        else otherwise(Value);
    }
}
