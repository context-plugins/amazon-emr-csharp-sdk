using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The state of the job flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateJobFlowExecutionStatusDetail>))]
public sealed class StateJobFlowExecutionStatusDetail : OpenStringEnum<StateJobFlowExecutionStatusDetail>
{
    private StateJobFlowExecutionStatusDetail(string value) : base(value)
    {
    }

    public static readonly StateJobFlowExecutionStatusDetail Starting = new("STARTING");

    public static readonly StateJobFlowExecutionStatusDetail Bootstrapping = new("BOOTSTRAPPING");

    public static readonly StateJobFlowExecutionStatusDetail Running = new("RUNNING");

    public static readonly StateJobFlowExecutionStatusDetail Waiting = new("WAITING");

    public static readonly StateJobFlowExecutionStatusDetail ShuttingDown = new("SHUTTING_DOWN");

    public static readonly StateJobFlowExecutionStatusDetail Terminated = new("TERMINATED");

    public static readonly StateJobFlowExecutionStatusDetail Completed = new("COMPLETED");

    public static readonly StateJobFlowExecutionStatusDetail Failed = new("FAILED");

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
