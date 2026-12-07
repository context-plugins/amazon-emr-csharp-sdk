using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// State of instance group. The following values are no longer supported: STARTING, TERMINATED, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateInstanceGroupDetail>))]
public sealed class StateInstanceGroupDetail : OpenStringEnum<StateInstanceGroupDetail>
{
    private StateInstanceGroupDetail(string value) : base(value)
    {
    }

    public static readonly StateInstanceGroupDetail Provisioning = new("PROVISIONING");

    public static readonly StateInstanceGroupDetail Bootstrapping = new("BOOTSTRAPPING");

    public static readonly StateInstanceGroupDetail Running = new("RUNNING");

    public static readonly StateInstanceGroupDetail Reconfiguring = new("RECONFIGURING");

    public static readonly StateInstanceGroupDetail Resizing = new("RESIZING");

    public static readonly StateInstanceGroupDetail Suspended = new("SUSPENDED");

    public static readonly StateInstanceGroupDetail Terminating = new("TERMINATING");

    public static readonly StateInstanceGroupDetail Terminated = new("TERMINATED");

    public static readonly StateInstanceGroupDetail Arrested = new("ARRESTED");

    public static readonly StateInstanceGroupDetail ShuttingDown = new("SHUTTING_DOWN");

    public static readonly StateInstanceGroupDetail Ended = new("ENDED");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onBootstrapping,
        Func<TResult> onRunning,
        Func<TResult> onReconfiguring,
        Func<TResult> onResizing,
        Func<TResult> onSuspended,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onArrested,
        Func<TResult> onShuttingDown,
        Func<TResult> onEnded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Bootstrapping => onBootstrapping(),
            _ when this == Running => onRunning(),
            _ when this == Reconfiguring => onReconfiguring(),
            _ when this == Resizing => onResizing(),
            _ when this == Suspended => onSuspended(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Arrested => onArrested(),
            _ when this == ShuttingDown => onShuttingDown(),
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning,
        Action onBootstrapping,
        Action onRunning,
        Action onReconfiguring,
        Action onResizing,
        Action onSuspended,
        Action onTerminating,
        Action onTerminated,
        Action onArrested,
        Action onShuttingDown,
        Action onEnded,
        Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Bootstrapping) onBootstrapping();
        else if (this == Running) onRunning();
        else if (this == Reconfiguring) onReconfiguring();
        else if (this == Resizing) onResizing();
        else if (this == Suspended) onSuspended();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Arrested) onArrested();
        else if (this == ShuttingDown) onShuttingDown();
        else if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
