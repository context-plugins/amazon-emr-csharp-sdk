using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The current state of the session. Valid values are SUBMITTED, STARTING, STARTED, IDLE, BUSY, TERMINATING, TERMINATED, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEmrSessionApi>))]
public sealed class StateAmazonEmrSessionApi : OpenStringEnum<StateAmazonEmrSessionApi>
{
    private StateAmazonEmrSessionApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEmrSessionApi Submitted = new("SUBMITTED");

    public static readonly StateAmazonEmrSessionApi Starting = new("STARTING");

    public static readonly StateAmazonEmrSessionApi Started = new("STARTED");

    public static readonly StateAmazonEmrSessionApi Idle = new("IDLE");

    public static readonly StateAmazonEmrSessionApi Busy = new("BUSY");

    public static readonly StateAmazonEmrSessionApi Terminating = new("TERMINATING");

    public static readonly StateAmazonEmrSessionApi Terminated = new("TERMINATED");

    public static readonly StateAmazonEmrSessionApi Failed = new("FAILED");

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
