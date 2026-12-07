using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The programmatic code for the state change reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code InternalError = new("INTERNAL_ERROR");

    public static readonly Code ValidationError = new("VALIDATION_ERROR");

    public static readonly Code InstanceFailure = new("INSTANCE_FAILURE");

    public static readonly Code InstanceFleetTimeout = new("INSTANCE_FLEET_TIMEOUT");

    public static readonly Code BootstrapFailure = new("BOOTSTRAP_FAILURE");

    public static readonly Code UserRequest = new("USER_REQUEST");

    public static readonly Code StepFailure = new("STEP_FAILURE");

    public static readonly Code AllStepsCompleted = new("ALL_STEPS_COMPLETED");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onValidationError,
        Func<TResult> onInstanceFailure,
        Func<TResult> onInstanceFleetTimeout,
        Func<TResult> onBootstrapFailure,
        Func<TResult> onUserRequest,
        Func<TResult> onStepFailure,
        Func<TResult> onAllStepsCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == ValidationError => onValidationError(),
            _ when this == InstanceFailure => onInstanceFailure(),
            _ when this == InstanceFleetTimeout => onInstanceFleetTimeout(),
            _ when this == BootstrapFailure => onBootstrapFailure(),
            _ when this == UserRequest => onUserRequest(),
            _ when this == StepFailure => onStepFailure(),
            _ when this == AllStepsCompleted => onAllStepsCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onValidationError,
        Action onInstanceFailure,
        Action onInstanceFleetTimeout,
        Action onBootstrapFailure,
        Action onUserRequest,
        Action onStepFailure,
        Action onAllStepsCompleted,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == ValidationError) onValidationError();
        else if (this == InstanceFailure) onInstanceFailure();
        else if (this == InstanceFleetTimeout) onInstanceFleetTimeout();
        else if (this == BootstrapFailure) onBootstrapFailure();
        else if (this == UserRequest) onUserRequest();
        else if (this == StepFailure) onStepFailure();
        else if (this == AllStepsCompleted) onAllStepsCompleted();
        else otherwise(Value);
    }
}
