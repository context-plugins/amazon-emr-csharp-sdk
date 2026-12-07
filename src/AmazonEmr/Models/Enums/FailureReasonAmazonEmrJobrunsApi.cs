using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The reasons why the job run has failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureReasonAmazonEmrJobrunsApi>))]
public sealed class FailureReasonAmazonEmrJobrunsApi : OpenStringEnum<FailureReasonAmazonEmrJobrunsApi>
{
    private FailureReasonAmazonEmrJobrunsApi(string value) : base(value)
    {
    }

    public static readonly FailureReasonAmazonEmrJobrunsApi InternalError = new("INTERNAL_ERROR");

    public static readonly FailureReasonAmazonEmrJobrunsApi UserError = new("USER_ERROR");

    public static readonly FailureReasonAmazonEmrJobrunsApi ValidationError = new("VALIDATION_ERROR");

    public static readonly FailureReasonAmazonEmrJobrunsApi ClusterUnavailable = new("CLUSTER_UNAVAILABLE");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onUserError,
        Func<TResult> onValidationError,
        Func<TResult> onClusterUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == UserError => onUserError(),
            _ when this == ValidationError => onValidationError(),
            _ when this == ClusterUnavailable => onClusterUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onUserError,
        Action onValidationError,
        Action onClusterUnavailable,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == UserError) onUserError();
        else if (this == ValidationError) onValidationError();
        else if (this == ClusterUnavailable) onClusterUnavailable();
        else otherwise(Value);
    }
}
