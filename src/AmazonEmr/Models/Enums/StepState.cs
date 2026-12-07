using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StepState>))]
public sealed class StepState : OpenStringEnum<StepState>
{
    private StepState(string value) : base(value)
    {
    }

    public static readonly StepState Pending = new("PENDING");

    public static readonly StepState CancelPending = new("CANCEL_PENDING");

    public static readonly StepState Running = new("RUNNING");

    public static readonly StepState Completed = new("COMPLETED");

    public static readonly StepState Cancelled = new("CANCELLED");

    public static readonly StepState Failed = new("FAILED");

    public static readonly StepState Interrupted = new("INTERRUPTED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCancelPending,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onInterrupted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == CancelPending => onCancelPending(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == Interrupted => onInterrupted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onCancelPending,
        Action onRunning,
        Action onCompleted,
        Action onCancelled,
        Action onFailed,
        Action onInterrupted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == CancelPending) onCancelPending();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == Interrupted) onInterrupted();
        else otherwise(Value);
    }
}
