using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The TLS certificate type. Acceptable values: PEM or Custom.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CertificateProviderType>))]
public sealed class CertificateProviderType : OpenStringEnum<CertificateProviderType>
{
    private CertificateProviderType(string value) : base(value)
    {
    }

    public static readonly CertificateProviderType Pem = new("PEM");

    public TResult Match<TResult>(Func<TResult> onPem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pem => onPem(),
            _ => otherwise(Value)
        };

    public void Match(Action onPem, Action<string> otherwise)
    {
        if (this == Pem) onPem();
        else otherwise(Value);
    }
}
