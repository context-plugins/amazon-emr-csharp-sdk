using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The status of the notebook execution. START_PENDING indicates that the cluster has received the execution request but execution has not begun. STARTING indicates that the execution is starting on the cluster. RUNNING indicates that the execution is being processed by the cluster. FINISHING indicates that execution processing is in the final stages. FINISHED indicates that the execution has completed without error. FAILING indicates that the execution is failing and will not finish successfully. FAILED indicates that the execution failed. STOP_PENDING indicates that the cluster has received a S
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status StartPending = new("START_PENDING");

    public static readonly Status Starting = new("STARTING");

    public static readonly Status Running = new("RUNNING");

    public static readonly Status Finishing = new("FINISHING");

    public static readonly Status Finished = new("FINISHED");

    public static readonly Status Failing = new("FAILING");

    public static readonly Status Failed = new("FAILED");

    public static readonly Status StopPending = new("STOP_PENDING");

    public static readonly Status Stopping = new("STOPPING");

    public static readonly Status Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onStartPending,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onFinishing,
        Func<TResult> onFinished,
        Func<TResult> onFailing,
        Func<TResult> onFailed,
        Func<TResult> onStopPending,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StartPending => onStartPending(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Finishing => onFinishing(),
            _ when this == Finished => onFinished(),
            _ when this == Failing => onFailing(),
            _ when this == Failed => onFailed(),
            _ when this == StopPending => onStopPending(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStartPending,
        Action onStarting,
        Action onRunning,
        Action onFinishing,
        Action onFinished,
        Action onFailing,
        Action onFailed,
        Action onStopPending,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == StartPending) onStartPending();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Finishing) onFinishing();
        else if (this == Finished) onFinished();
        else if (this == Failing) onFailing();
        else if (this == Failed) onFailed();
        else if (this == StopPending) onStopPending();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
