using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The code indicating the reason for the change in status.USER_REQUEST indicates that the scaling policy status was changed by a user. PROVISION_FAILURE indicates that the status change was because the policy failed to provision. CLEANUP_FAILURE indicates an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonEmrInstanceGroupApi>))]
public sealed class CodeAmazonEmrInstanceGroupApi : OpenStringEnum<CodeAmazonEmrInstanceGroupApi>
{
    private CodeAmazonEmrInstanceGroupApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonEmrInstanceGroupApi UserRequest = new("USER_REQUEST");

    public static readonly CodeAmazonEmrInstanceGroupApi ProvisionFailure = new("PROVISION_FAILURE");

    public static readonly CodeAmazonEmrInstanceGroupApi CleanupFailure = new("CLEANUP_FAILURE");

    public TResult Match<TResult>(Func<TResult> onUserRequest,
        Func<TResult> onProvisionFailure,
        Func<TResult> onCleanupFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserRequest => onUserRequest(),
            _ when this == ProvisionFailure => onProvisionFailure(),
            _ when this == CleanupFailure => onCleanupFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserRequest,
        Action onProvisionFailure,
        Action onCleanupFailure,
        Action<string> otherwise)
    {
        if (this == UserRequest) onUserRequest();
        else if (this == ProvisionFailure) onProvisionFailure();
        else if (this == CleanupFailure) onCleanupFailure();
        else otherwise(Value);
    }
}
