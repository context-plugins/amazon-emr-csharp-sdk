using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The action to take when the step fails. Use one of the following values: TERMINATE_CLUSTER - Shuts down the cluster. CANCEL_AND_WAIT - Cancels any pending steps and returns the cluster to the WAITING state. CONTINUE - Continues to the next step in the queue. TERMINATE_JOB_FLOW - Shuts down the cluster. TERMINATE_JOB_FLOW is provided for backward compatibility. We recommend using TERMINATE_CLUSTER instead. If a cluster's StepConcurrencyLevel is greater than 1, do not use AddJobFlowSteps to submit a step with this parameter set to CANCEL_AND_WAIT or TERMINATE_CLUSTER. The step is not submitted a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionOnFailure>))]
public sealed class ActionOnFailure : OpenStringEnum<ActionOnFailure>
{
    private ActionOnFailure(string value) : base(value)
    {
    }

    public static readonly ActionOnFailure TerminateJobFlow = new("TERMINATE_JOB_FLOW");

    public static readonly ActionOnFailure TerminateCluster = new("TERMINATE_CLUSTER");

    public static readonly ActionOnFailure CancelAndWait = new("CANCEL_AND_WAIT");

    public static readonly ActionOnFailure Continue = new("CONTINUE");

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
