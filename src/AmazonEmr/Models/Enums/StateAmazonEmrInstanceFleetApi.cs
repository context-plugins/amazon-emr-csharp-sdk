using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// A code representing the instance fleet status. PROVISIONING—The instance fleet is provisioning Amazon EC2 resources and is not yet ready to run jobs. BOOTSTRAPPING—Amazon EC2 instances and other resources have been provisioned and the bootstrap actions specified for the instances are underway. RUNNING—Amazon EC2 instances and other resources are running. They are either executing jobs or waiting to execute jobs. RESIZING—A resize operation is underway. Amazon EC2 instances are either being added or removed. SUSPENDED—A resize operation could not complete. Existing Amazon EC2 instances are runn
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEmrInstanceFleetApi>))]
public sealed class StateAmazonEmrInstanceFleetApi : OpenStringEnum<StateAmazonEmrInstanceFleetApi>
{
    private StateAmazonEmrInstanceFleetApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEmrInstanceFleetApi Provisioning = new("PROVISIONING");

    public static readonly StateAmazonEmrInstanceFleetApi Bootstrapping = new("BOOTSTRAPPING");

    public static readonly StateAmazonEmrInstanceFleetApi Running = new("RUNNING");

    public static readonly StateAmazonEmrInstanceFleetApi Resizing = new("RESIZING");

    public static readonly StateAmazonEmrInstanceFleetApi Reconfiguring = new("RECONFIGURING");

    public static readonly StateAmazonEmrInstanceFleetApi Suspended = new("SUSPENDED");

    public static readonly StateAmazonEmrInstanceFleetApi Terminating = new("TERMINATING");

    public static readonly StateAmazonEmrInstanceFleetApi Terminated = new("TERMINATED");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onBootstrapping,
        Func<TResult> onRunning,
        Func<TResult> onResizing,
        Func<TResult> onReconfiguring,
        Func<TResult> onSuspended,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Bootstrapping => onBootstrapping(),
            _ when this == Running => onRunning(),
            _ when this == Resizing => onResizing(),
            _ when this == Reconfiguring => onReconfiguring(),
            _ when this == Suspended => onSuspended(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning,
        Action onBootstrapping,
        Action onRunning,
        Action onResizing,
        Action onReconfiguring,
        Action onSuspended,
        Action onTerminating,
        Action onTerminated,
        Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Bootstrapping) onBootstrapping();
        else if (this == Running) onRunning();
        else if (this == Resizing) onResizing();
        else if (this == Reconfiguring) onReconfiguring();
        else if (this == Suspended) onSuspended();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}
