using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The programmable code for the state change reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeInstanceStateChangeReason>))]
public sealed class CodeInstanceStateChangeReason : OpenStringEnum<CodeInstanceStateChangeReason>
{
    private CodeInstanceStateChangeReason(string value) : base(value)
    {
    }

    public static readonly CodeInstanceStateChangeReason InternalError = new("INTERNAL_ERROR");

    public static readonly CodeInstanceStateChangeReason ValidationError = new("VALIDATION_ERROR");

    public static readonly CodeInstanceStateChangeReason InstanceFailure = new("INSTANCE_FAILURE");

    public static readonly CodeInstanceStateChangeReason BootstrapFailure = new("BOOTSTRAP_FAILURE");

    public static readonly CodeInstanceStateChangeReason ClusterTerminated = new("CLUSTER_TERMINATED");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onValidationError,
        Func<TResult> onInstanceFailure,
        Func<TResult> onBootstrapFailure,
        Func<TResult> onClusterTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == ValidationError => onValidationError(),
            _ when this == InstanceFailure => onInstanceFailure(),
            _ when this == BootstrapFailure => onBootstrapFailure(),
            _ when this == ClusterTerminated => onClusterTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onValidationError,
        Action onInstanceFailure,
        Action onBootstrapFailure,
        Action onClusterTerminated,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == ValidationError) onValidationError();
        else if (this == InstanceFailure) onInstanceFailure();
        else if (this == BootstrapFailure) onBootstrapFailure();
        else if (this == ClusterTerminated) onClusterTerminated();
        else otherwise(Value);
    }
}
