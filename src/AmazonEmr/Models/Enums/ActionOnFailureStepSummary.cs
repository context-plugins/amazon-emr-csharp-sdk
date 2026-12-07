using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The action to take when the cluster step fails. Possible values are TERMINATE_CLUSTER, CANCEL_AND_WAIT, and CONTINUE. TERMINATE_JOB_FLOW is available for backward compatibility.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionOnFailureStepSummary>))]
public sealed class ActionOnFailureStepSummary : OpenStringEnum<ActionOnFailureStepSummary>
{
    private ActionOnFailureStepSummary(string value) : base(value)
    {
    }

    public static readonly ActionOnFailureStepSummary TerminateJobFlow = new("TERMINATE_JOB_FLOW");

    public static readonly ActionOnFailureStepSummary TerminateCluster = new("TERMINATE_CLUSTER");

    public static readonly ActionOnFailureStepSummary CancelAndWait = new("CANCEL_AND_WAIT");

    public static readonly ActionOnFailureStepSummary Continue = new("CONTINUE");

    public TResult Match<TResult>(Func<TResult> onTerminateJobFlow,
        Func<TResult> onTerminateCluster,
        Func<TResult> onCancelAndWait,
        Func<TResult> onContinue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TerminateJobFlow => onTerminateJobFlow(),
            _ when this == TerminateCluster => onTerminateCluster(),
            _ when this == CancelAndWait => onCancelAndWait(),
            _ when this == Continue => onContinue(),
            _ => otherwise(Value)
        };

    public void Match(Action onTerminateJobFlow,
        Action onTerminateCluster,
        Action onCancelAndWait,
        Action onContinue,
        Action<string> otherwise)
    {
        if (this == TerminateJobFlow) onTerminateJobFlow();
        else if (this == TerminateCluster) onTerminateCluster();
        else if (this == CancelAndWait) onCancelAndWait();
        else if (this == Continue) onContinue();
        else otherwise(Value);
    }
}
