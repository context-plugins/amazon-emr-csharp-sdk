using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobFlowState>))]
public sealed class JobFlowState : OpenStringEnum<JobFlowState>
{
    private JobFlowState(string value) : base(value)
    {
    }

    public static readonly JobFlowState Starting = new("STARTING");

    public static readonly JobFlowState Bootstrapping = new("BOOTSTRAPPING");

    public static readonly JobFlowState Running = new("RUNNING");

    public static readonly JobFlowState Waiting = new("WAITING");

    public static readonly JobFlowState ShuttingDown = new("SHUTTING_DOWN");

    public static readonly JobFlowState Terminated = new("TERMINATED");

    public static readonly JobFlowState Completed = new("COMPLETED");

    public static readonly JobFlowState Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onBootstrapping,
        Func<TResult> onRunning,
        Func<TResult> onWaiting,
        Func<TResult> onShuttingDown,
        Func<TResult> onTerminated,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == Bootstrapping => onBootstrapping(),
            _ when this == Running => onRunning(),
            _ when this == Waiting => onWaiting(),
            _ when this == ShuttingDown => onShuttingDown(),
            _ when this == Terminated => onTerminated(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting,
        Action onBootstrapping,
        Action onRunning,
        Action onWaiting,
        Action onShuttingDown,
        Action onTerminated,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == Bootstrapping) onBootstrapping();
        else if (this == Running) onRunning();
        else if (this == Waiting) onWaiting();
        else if (this == ShuttingDown) onShuttingDown();
        else if (this == Terminated) onTerminated();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
