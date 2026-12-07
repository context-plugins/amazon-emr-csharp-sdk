using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The state of the virtual cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEmrVirtualClustersApi>))]
public sealed class StateAmazonEmrVirtualClustersApi : OpenStringEnum<StateAmazonEmrVirtualClustersApi>
{
    private StateAmazonEmrVirtualClustersApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEmrVirtualClustersApi Running = new("RUNNING");

    public static readonly StateAmazonEmrVirtualClustersApi Terminating = new("TERMINATING");

    public static readonly StateAmazonEmrVirtualClustersApi Terminated = new("TERMINATED");

    public static readonly StateAmazonEmrVirtualClustersApi Arrested = new("ARRESTED");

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
