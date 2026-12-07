using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Indicates the status of the automatic scaling policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEmrInstanceGroupApi>))]
public sealed class StateAmazonEmrInstanceGroupApi : OpenStringEnum<StateAmazonEmrInstanceGroupApi>
{
    private StateAmazonEmrInstanceGroupApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEmrInstanceGroupApi Pending = new("PENDING");

    public static readonly StateAmazonEmrInstanceGroupApi Attaching = new("ATTACHING");

    public static readonly StateAmazonEmrInstanceGroupApi Attached = new("ATTACHED");

    public static readonly StateAmazonEmrInstanceGroupApi Detaching = new("DETACHING");

    public static readonly StateAmazonEmrInstanceGroupApi Detached = new("DETACHED");

    public static readonly StateAmazonEmrInstanceGroupApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAttaching,
        Func<TResult> onAttached,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Attaching => onAttaching(),
            _ when this == Attached => onAttached(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAttaching,
        Action onAttached,
        Action onDetaching,
        Action onDetached,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Attaching) onAttaching();
        else if (this == Attached) onAttached();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
