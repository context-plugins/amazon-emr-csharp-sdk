using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Amazon EC2 Placement Group strategy associated with instance role. Starting with Amazon EMR release 5.23.0, the only supported placement strategy is SPREAD for the MASTER instance role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlacementStrategy>))]
public sealed class PlacementStrategy : OpenStringEnum<PlacementStrategy>
{
    private PlacementStrategy(string value) : base(value)
    {
    }

    public static readonly PlacementStrategy Spread = new("SPREAD");

    public static readonly PlacementStrategy Partition = new("PARTITION");

    public static readonly PlacementStrategy Cluster = new("CLUSTER");

    public static readonly PlacementStrategy None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onSpread,
        Func<TResult> onPartition,
        Func<TResult> onCluster,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spread => onSpread(),
            _ when this == Partition => onPartition(),
            _ when this == Cluster => onCluster(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpread, Action onPartition, Action onCluster, Action onNone, Action<string> otherwise)
    {
        if (this == Spread) onSpread();
        else if (this == Partition) onPartition();
        else if (this == Cluster) onCluster();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
