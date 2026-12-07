using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies the way that individual Amazon EC2 instances terminate when an automatic scale-in activity occurs or an instance group is resized. TERMINATE_AT_INSTANCE_HOUR indicates that Amazon EMR terminates nodes at the instance-hour boundary, regardless of when the request to terminate the instance was submitted. This option is only available with Amazon EMR 5.1.0 and later and is the default for clusters created using that version. TERMINATE_AT_TASK_COMPLETION indicates that Amazon EMR adds nodes to a deny list and drains tasks from nodes before terminating the Amazon EC2 instances, regardless
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScaleDownBehaviorRunJobFlowInput>))]
public sealed class ScaleDownBehaviorRunJobFlowInput : OpenStringEnum<ScaleDownBehaviorRunJobFlowInput>
{
    private ScaleDownBehaviorRunJobFlowInput(string value) : base(value)
    {
    }

    public static readonly ScaleDownBehaviorRunJobFlowInput TerminateAtInstanceHour = new("TERMINATE_AT_INSTANCE_HOUR");

    public static readonly ScaleDownBehaviorRunJobFlowInput TerminateAtTaskCompletion = new(
        "TERMINATE_AT_TASK_COMPLETION");

    public TResult Match<TResult>(Func<TResult> onTerminateAtInstanceHour,
        Func<TResult> onTerminateAtTaskCompletion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TerminateAtInstanceHour => onTerminateAtInstanceHour(),
            _ when this == TerminateAtTaskCompletion => onTerminateAtTaskCompletion(),
            _ => otherwise(Value)
        };

    public void Match(Action onTerminateAtInstanceHour, Action onTerminateAtTaskCompletion, Action<string> otherwise)
    {
        if (this == TerminateAtInstanceHour) onTerminateAtInstanceHour();
        else if (this == TerminateAtTaskCompletion) onTerminateAtTaskCompletion();
        else otherwise(Value);
    }
}
