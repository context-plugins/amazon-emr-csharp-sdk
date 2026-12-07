using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LogTypeUploadPolicy>))]
public sealed class LogTypeUploadPolicy : OpenStringEnum<LogTypeUploadPolicy>
{
    private LogTypeUploadPolicy(string value) : base(value)
    {
    }

    public static readonly LogTypeUploadPolicy EmrManaged = new("emr-managed");

    public static readonly LogTypeUploadPolicy OnCustomerS3Only = new("on-customer-s3only");

    public static readonly LogTypeUploadPolicy Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEmrManaged,
        Func<TResult> onOnCustomerS3Only,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EmrManaged => onEmrManaged(),
            _ when this == OnCustomerS3Only => onOnCustomerS3Only(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmrManaged, Action onOnCustomerS3Only, Action onDisabled, Action<string> otherwise)
    {
        if (this == EmrManaged) onEmrManaged();
        else if (this == OnCustomerS3Only) onOnCustomerS3Only();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
