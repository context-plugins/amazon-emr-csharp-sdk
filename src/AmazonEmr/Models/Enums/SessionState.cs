using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SessionState>))]
public sealed class SessionState : OpenStringEnum<SessionState>
{
    private SessionState(string value) : base(value)
    {
    }

    public static readonly SessionState Submitted = new("SUBMITTED");

    public static readonly SessionState Starting = new("STARTING");

    public static readonly SessionState Started = new("STARTED");

    public static readonly SessionState Idle = new("IDLE");

    public static readonly SessionState Busy = new("BUSY");

    public static readonly SessionState Terminating = new("TERMINATING");

    public static readonly SessionState Terminated = new("TERMINATED");

    public static readonly SessionState Failed = new("FAILED");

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
