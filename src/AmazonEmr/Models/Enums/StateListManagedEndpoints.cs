using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StateListManagedEndpoints>))]
public sealed class StateListManagedEndpoints : OpenStringEnum<StateListManagedEndpoints>
{
    private StateListManagedEndpoints(string value) : base(value)
    {
    }

    public static readonly StateListManagedEndpoints Creating = new("CREATING");

    public static readonly StateListManagedEndpoints Active = new("ACTIVE");

    public static readonly StateListManagedEndpoints Terminating = new("TERMINATING");

    public static readonly StateListManagedEndpoints Terminated = new("TERMINATED");

    public static readonly StateListManagedEndpoints TerminatedWithErrors = new("TERMINATED_WITH_ERRORS");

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
