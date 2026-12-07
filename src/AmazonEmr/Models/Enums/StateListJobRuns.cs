using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListJobRuns>))]
public sealed class StateListJobRuns : OpenStringEnum<StateListJobRuns>
{
    private StateListJobRuns(string value) : base(value)
    {
    }

    public static readonly StateListJobRuns Pending = new("PENDING");

    public static readonly StateListJobRuns Submitted = new("SUBMITTED");

    public static readonly StateListJobRuns Running = new("RUNNING");

    public static readonly StateListJobRuns Failed = new("FAILED");

    public static readonly StateListJobRuns Cancelled = new("CANCELLED");

    public static readonly StateListJobRuns CancelPending = new("CANCEL_PENDING");

    public static readonly StateListJobRuns Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSubmitted,
        Func<TResult> onRunning,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onCancelPending,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Submitted => onSubmitted(),
            _ when this == Running => onRunning(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == CancelPending => onCancelPending(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onSubmitted,
        Action onRunning,
        Action onFailed,
        Action onCancelled,
        Action onCancelPending,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Submitted) onSubmitted();
        else if (this == Running) onRunning();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == CancelPending) onCancelPending();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
