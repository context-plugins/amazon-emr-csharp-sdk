using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// A code corresponding to the reason the state change occurred.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonEmrInstanceFleetApi>))]
public sealed class CodeAmazonEmrInstanceFleetApi : OpenStringEnum<CodeAmazonEmrInstanceFleetApi>
{
    private CodeAmazonEmrInstanceFleetApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonEmrInstanceFleetApi InternalError = new("INTERNAL_ERROR");

    public static readonly CodeAmazonEmrInstanceFleetApi ValidationError = new("VALIDATION_ERROR");

    public static readonly CodeAmazonEmrInstanceFleetApi InstanceFailure = new("INSTANCE_FAILURE");

    public static readonly CodeAmazonEmrInstanceFleetApi ClusterTerminated = new("CLUSTER_TERMINATED");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onValidationError,
        Func<TResult> onInstanceFailure,
        Func<TResult> onClusterTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == ValidationError => onValidationError(),
            _ when this == InstanceFailure => onInstanceFailure(),
            _ when this == ClusterTerminated => onClusterTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onValidationError,
        Action onInstanceFailure,
        Action onClusterTerminated,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == ValidationError) onValidationError();
        else if (this == InstanceFailure) onInstanceFailure();
        else if (this == ClusterTerminated) onClusterTerminated();
        else otherwise(Value);
    }
}
