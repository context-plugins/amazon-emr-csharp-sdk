using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError : ApiError
{
    private readonly Optional<EmrContainersInternalServerException> _emrContainersInternalServerExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError(Optional<EmrContainersInternalServerException> emrContainersInternalServerExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _emrContainersInternalServerExceptionValue = emrContainersInternalServerExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsEmrContainersInternalServerException(EmrContainersInternalServerException value) =>
        new(Optional<EmrContainersInternalServerException>.Some(value), default, default);

    private static CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, Optional<ValidationExceptionModel>.Some(value), default);

    private static CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value) =>
        _emrContainersInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EmrContainersInternalServerException, TResult> onEmrContainersInternalServerException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmrContainersInternalServerException(
                out var emrContainersInternalServerExceptionValue) => onEmrContainersInternalServerException(
                emrContainersInternalServerExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError)} holds no value.")
        };

    public void Match(Action<EmrContainersInternalServerException> onEmrContainersInternalServerException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetEmrContainersInternalServerException(
            out var emrContainersInternalServerExceptionValue)) onEmrContainersInternalServerException(
            emrContainersInternalServerExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError)} holds no value.");
    }

    private static Task<CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            500 => response.Json<EmrContainersInternalServerException>().As(AsEmrContainersInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError> Response { get; } = new(
        Create);
}
