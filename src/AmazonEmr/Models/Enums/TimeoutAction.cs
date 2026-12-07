using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The action to take when TargetSpotCapacity has not been fulfilled when the TimeoutDurationMinutes has expired; that is, when all Spot Instances could not be provisioned within the Spot provisioning timeout. Valid values are TERMINATE_CLUSTER and SWITCH_TO_ON_DEMAND. SWITCH_TO_ON_DEMAND specifies that if no Spot Instances are available, On-Demand Instances should be provisioned to fulfill any remaining Spot capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeoutAction>))]
public sealed class TimeoutAction : OpenStringEnum<TimeoutAction>
{
    private TimeoutAction(string value) : base(value)
    {
    }

    public static readonly TimeoutAction SwitchToOnDemand = new("SWITCH_TO_ON_DEMAND");

    public static readonly TimeoutAction TerminateCluster = new("TERMINATE_CLUSTER");

    public TResult Match<TResult>(Func<TResult> onSwitchToOnDemand,
        Func<TResult> onTerminateCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SwitchToOnDemand => onSwitchToOnDemand(),
            _ when this == TerminateCluster => onTerminateCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onSwitchToOnDemand, Action onTerminateCluster, Action<string> otherwise)
    {
        if (this == SwitchToOnDemand) onSwitchToOnDemand();
        else if (this == TerminateCluster) onTerminateCluster();
        else otherwise(Value);
    }
}
