using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListVirtualClusters>))]
public sealed class StateListVirtualClusters : OpenStringEnum<StateListVirtualClusters>
{
    private StateListVirtualClusters(string value) : base(value)
    {
    }

    public static readonly StateListVirtualClusters Running = new("RUNNING");

    public static readonly StateListVirtualClusters Terminating = new("TERMINATING");

    public static readonly StateListVirtualClusters Terminated = new("TERMINATED");

    public static readonly StateListVirtualClusters Arrested = new("ARRESTED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onArrested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Arrested => onArrested(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onTerminating,
        Action onTerminated,
        Action onArrested,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Arrested) onArrested();
        else otherwise(Value);
    }
}
