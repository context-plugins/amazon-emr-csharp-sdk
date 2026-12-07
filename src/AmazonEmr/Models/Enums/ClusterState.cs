using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ClusterState>))]
public sealed class ClusterState : OpenStringEnum<ClusterState>
{
    private ClusterState(string value) : base(value)
    {
    }

    public static readonly ClusterState Starting = new("STARTING");

    public static readonly ClusterState Bootstrapping = new("BOOTSTRAPPING");

    public static readonly ClusterState Running = new("RUNNING");

    public static readonly ClusterState Waiting = new("WAITING");

    public static readonly ClusterState Terminating = new("TERMINATING");

    public static readonly ClusterState Terminated = new("TERMINATED");

    public static readonly ClusterState TerminatedWithErrors = new("TERMINATED_WITH_ERRORS");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onBootstrapping,
        Func<TResult> onRunning,
        Func<TResult> onWaiting,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onTerminatedWithErrors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == Bootstrapping => onBootstrapping(),
            _ when this == Running => onRunning(),
            _ when this == Waiting => onWaiting(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == TerminatedWithErrors => onTerminatedWithErrors(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting,
        Action onBootstrapping,
        Action onRunning,
        Action onWaiting,
        Action onTerminating,
        Action onTerminated,
        Action onTerminatedWithErrors,
        Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == Bootstrapping) onBootstrapping();
        else if (this == Running) onRunning();
        else if (this == Waiting) onWaiting();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == TerminatedWithErrors) onTerminatedWithErrors();
        else otherwise(Value);
    }
}
