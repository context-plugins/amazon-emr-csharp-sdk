using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The state of the step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateStepExecutionStatusDetail>))]
public sealed class StateStepExecutionStatusDetail : OpenStringEnum<StateStepExecutionStatusDetail>
{
    private StateStepExecutionStatusDetail(string value) : base(value)
    {
    }

    public static readonly StateStepExecutionStatusDetail Pending = new("PENDING");

    public static readonly StateStepExecutionStatusDetail Running = new("RUNNING");

    public static readonly StateStepExecutionStatusDetail Continue = new("CONTINUE");

    public static readonly StateStepExecutionStatusDetail Completed = new("COMPLETED");

    public static readonly StateStepExecutionStatusDetail Cancelled = new("CANCELLED");

    public static readonly StateStepExecutionStatusDetail Failed = new("FAILED");

    public static readonly StateStepExecutionStatusDetail Interrupted = new("INTERRUPTED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onContinue,
        Func<TResult> onCompleted,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onInterrupted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Continue => onContinue(),
            _ when this == Completed => onCompleted(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == Interrupted => onInterrupted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onContinue,
        Action onCompleted,
        Action onCancelled,
        Action onFailed,
        Action onInterrupted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Continue) onContinue();
        else if (this == Completed) onCompleted();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == Interrupted) onInterrupted();
        else otherwise(Value);
    }
}
