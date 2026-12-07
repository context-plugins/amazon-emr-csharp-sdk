using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The action to take when the cluster step fails. Possible values are TERMINATE_CLUSTER, CANCEL_AND_WAIT, and CONTINUE. TERMINATE_JOB_FLOW is provided for backward compatibility. We recommend using TERMINATE_CLUSTER instead. If a cluster's StepConcurrencyLevel is greater than 1, do not use AddJobFlowSteps to submit a step with this parameter set to CANCEL_AND_WAIT or TERMINATE_CLUSTER. The step is not submitted and the action fails with a message that the ActionOnFailure setting is not valid. If you change a cluster's StepConcurrencyLevel to be greater than 1 while a step is running, the ActionO
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionOnFailureAmazonEmrStepApi>))]
public sealed class ActionOnFailureAmazonEmrStepApi : OpenStringEnum<ActionOnFailureAmazonEmrStepApi>
{
    private ActionOnFailureAmazonEmrStepApi(string value) : base(value)
    {
    }

    public static readonly ActionOnFailureAmazonEmrStepApi TerminateJobFlow = new("TERMINATE_JOB_FLOW");

    public static readonly ActionOnFailureAmazonEmrStepApi TerminateCluster = new("TERMINATE_CLUSTER");

    public static readonly ActionOnFailureAmazonEmrStepApi CancelAndWait = new("CANCEL_AND_WAIT");

    public static readonly ActionOnFailureAmazonEmrStepApi Continue = new("CONTINUE");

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
