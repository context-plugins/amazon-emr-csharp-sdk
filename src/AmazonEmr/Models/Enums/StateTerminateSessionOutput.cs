using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The state of the session after the terminate request has been accepted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateTerminateSessionOutput>))]
public sealed class StateTerminateSessionOutput : OpenStringEnum<StateTerminateSessionOutput>
{
    private StateTerminateSessionOutput(string value) : base(value)
    {
    }

    public static readonly StateTerminateSessionOutput Submitted = new("SUBMITTED");

    public static readonly StateTerminateSessionOutput Starting = new("STARTING");

    public static readonly StateTerminateSessionOutput Started = new("STARTED");

    public static readonly StateTerminateSessionOutput Idle = new("IDLE");

    public static readonly StateTerminateSessionOutput Busy = new("BUSY");

    public static readonly StateTerminateSessionOutput Terminating = new("TERMINATING");

    public static readonly StateTerminateSessionOutput Terminated = new("TERMINATED");

    public static readonly StateTerminateSessionOutput Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onStarting,
        Func<TResult> onStarted,
        Func<TResult> onIdle,
        Func<TResult> onBusy,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Starting => onStarting(),
            _ when this == Started => onStarted(),
            _ when this == Idle => onIdle(),
            _ when this == Busy => onBusy(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onStarting,
        Action onStarted,
        Action onIdle,
        Action onBusy,
        Action onTerminating,
        Action onTerminated,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Starting) onStarting();
        else if (this == Started) onStarted();
        else if (this == Idle) onIdle();
        else if (this == Busy) onBusy();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
