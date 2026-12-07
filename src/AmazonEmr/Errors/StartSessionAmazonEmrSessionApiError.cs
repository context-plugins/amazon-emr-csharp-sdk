using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class StartSessionAmazonEmrSessionApiError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<EmrServerlessInternalServerException> _emrServerlessInternalServerExceptionValue;

    private readonly Optional<EmrServerlessResourceNotFoundException> _emrServerlessResourceNotFoundExceptionValue;

    private readonly Optional<EmrServerlessValidationException> _emrServerlessValidationExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private StartSessionAmazonEmrSessionApiError(Optional<ConflictException> conflictExceptionValue,
        Optional<EmrServerlessInternalServerException> emrServerlessInternalServerExceptionValue,
        Optional<EmrServerlessResourceNotFoundException> emrServerlessResourceNotFoundExceptionValue,
        Optional<EmrServerlessValidationException> emrServerlessValidationExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _emrServerlessInternalServerExceptionValue = emrServerlessInternalServerExceptionValue;
        _emrServerlessResourceNotFoundExceptionValue = emrServerlessResourceNotFoundExceptionValue;
        _emrServerlessValidationExceptionValue = emrServerlessValidationExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
    }

    private static StartSessionAmazonEmrSessionApiError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static StartSessionAmazonEmrSessionApiError AsEmrServerlessInternalServerException(EmrServerlessInternalServerException value) =>
        new(default, Optional<EmrServerlessInternalServerException>.Some(value), default, default, default, default);

    private static StartSessionAmazonEmrSessionApiError AsEmrServerlessResourceNotFoundException(EmrServerlessResourceNotFoundException value) =>
        new(default, default, Optional<EmrServerlessResourceNotFoundException>.Some(value), default, default, default);

    private static StartSessionAmazonEmrSessionApiError AsEmrServerlessValidationException(EmrServerlessValidationException value) =>
        new(default, default, default, Optional<EmrServerlessValidationException>.Some(value), default, default);

    private static StartSessionAmazonEmrSessionApiError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default);

    private static StartSessionAmazonEmrSessionApiError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value) =>
        _emrServerlessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value) =>
        _emrServerlessResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value) =>
        _emrServerlessValidationExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<EmrServerlessInternalServerException, TResult> onEmrServerlessInternalServerException,
        Func<EmrServerlessResourceNotFoundException, TResult> onEmrServerlessResourceNotFoundException,
        Func<EmrServerlessValidationException, TResult> onEmrServerlessValidationException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetEmrServerlessInternalServerException(
                out var emrServerlessInternalServerExceptionValue) => onEmrServerlessInternalServerException(
                emrServerlessInternalServerExceptionValue),
            _ when TryGetEmrServerlessResourceNotFoundException(
                out var emrServerlessResourceNotFoundExceptionValue) => onEmrServerlessResourceNotFoundException(
                emrServerlessResourceNotFoundExceptionValue),
            _ when TryGetEmrServerlessValidationException(
                out var emrServerlessValidationExceptionValue) => onEmrServerlessValidationException(
                emrServerlessValidationExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartSessionAmazonEmrSessionApiError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<EmrServerlessInternalServerException> onEmrServerlessInternalServerException,
        Action<EmrServerlessResourceNotFoundException> onEmrServerlessResourceNotFoundException,
        Action<EmrServerlessValidationException> onEmrServerlessValidationException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetEmrServerlessInternalServerException(
            out var emrServerlessInternalServerExceptionValue)) onEmrServerlessInternalServerException(
            emrServerlessInternalServerExceptionValue);
        else if (TryGetEmrServerlessResourceNotFoundException(
            out var emrServerlessResourceNotFoundExceptionValue)) onEmrServerlessResourceNotFoundException(
            emrServerlessResourceNotFoundExceptionValue);
        else if (TryGetEmrServerlessValidationException(
            out var emrServerlessValidationExceptionValue)) onEmrServerlessValidationException(
            emrServerlessValidationExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartSessionAmazonEmrSessionApiError)} holds no value.");
    }

    private static Task<StartSessionAmazonEmrSessionApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EmrServerlessValidationException>().As(AsEmrServerlessValidationException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            404 => response.Json<EmrServerlessResourceNotFoundException>().As(AsEmrServerlessResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<EmrServerlessInternalServerException>().As(AsEmrServerlessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartSessionAmazonEmrSessionApiError> Response { get; } = new(Create);
}
