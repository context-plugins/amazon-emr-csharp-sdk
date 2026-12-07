using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The current state of the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateInstanceStatus>))]
public sealed class StateInstanceStatus : OpenStringEnum<StateInstanceStatus>
{
    private StateInstanceStatus(string value) : base(value)
    {
    }

    public static readonly StateInstanceStatus AwaitingFulfillment = new("AWAITING_FULFILLMENT");

    public static readonly StateInstanceStatus Provisioning = new("PROVISIONING");

    public static readonly StateInstanceStatus Bootstrapping = new("BOOTSTRAPPING");

    public static readonly StateInstanceStatus Running = new("RUNNING");

    public static readonly StateInstanceStatus Terminated = new("TERMINATED");

    public TResult Match<TResult>(Func<TResult> onAwaitingFulfillment,
        Func<TResult> onProvisioning,
        Func<TResult> onBootstrapping,
        Func<TResult> onRunning,
        Func<TResult> onTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwaitingFulfillment => onAwaitingFulfillment(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Bootstrapping => onBootstrapping(),
            _ when this == Running => onRunning(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwaitingFulfillment,
        Action onProvisioning,
        Action onBootstrapping,
        Action onRunning,
        Action onTerminated,
        Action<string> otherwise)
    {
        if (this == AwaitingFulfillment) onAwaitingFulfillment();
        else if (this == Provisioning) onProvisioning();
        else if (this == Bootstrapping) onBootstrapping();
        else if (this == Running) onRunning();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}
