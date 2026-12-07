using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The state of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEmrEndpointsApi>))]
public sealed class StateAmazonEmrEndpointsApi : OpenStringEnum<StateAmazonEmrEndpointsApi>
{
    private StateAmazonEmrEndpointsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEmrEndpointsApi Creating = new("CREATING");

    public static readonly StateAmazonEmrEndpointsApi Active = new("ACTIVE");

    public static readonly StateAmazonEmrEndpointsApi Terminating = new("TERMINATING");

    public static readonly StateAmazonEmrEndpointsApi Terminated = new("TERMINATED");

    public static readonly StateAmazonEmrEndpointsApi TerminatedWithErrors = new("TERMINATED_WITH_ERRORS");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onTerminatedWithErrors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == TerminatedWithErrors => onTerminatedWithErrors(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onTerminating,
        Action onTerminated,
        Action onTerminatedWithErrors,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == TerminatedWithErrors) onTerminatedWithErrors();
        else otherwise(Value);
    }
}
