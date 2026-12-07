using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The current state of the instance group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateInstanceGroupStatus>))]
public sealed class StateInstanceGroupStatus : OpenStringEnum<StateInstanceGroupStatus>
{
    private StateInstanceGroupStatus(string value) : base(value)
    {
    }

    public static readonly StateInstanceGroupStatus Provisioning = new("PROVISIONING");

    public static readonly StateInstanceGroupStatus Bootstrapping = new("BOOTSTRAPPING");

    public static readonly StateInstanceGroupStatus Running = new("RUNNING");

    public static readonly StateInstanceGroupStatus Reconfiguring = new("RECONFIGURING");

    public static readonly StateInstanceGroupStatus Resizing = new("RESIZING");

    public static readonly StateInstanceGroupStatus Suspended = new("SUSPENDED");

    public static readonly StateInstanceGroupStatus Terminating = new("TERMINATING");

    public static readonly StateInstanceGroupStatus Terminated = new("TERMINATED");

    public static readonly StateInstanceGroupStatus Arrested = new("ARRESTED");

    public static readonly StateInstanceGroupStatus ShuttingDown = new("SHUTTING_DOWN");

    public static readonly StateInstanceGroupStatus Ended = new("ENDED");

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
