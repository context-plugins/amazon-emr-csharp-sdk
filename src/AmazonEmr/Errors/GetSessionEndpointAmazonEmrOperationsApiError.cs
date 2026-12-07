using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class GetSessionEndpointAmazonEmrOperationsApiError : ApiError
{
    private readonly Optional<EmrServerlessInternalServerException> _emrServerlessInternalServerExceptionValue;

    private readonly Optional<EmrServerlessResourceNotFoundException> _emrServerlessResourceNotFoundExceptionValue;

    private readonly Optional<EmrServerlessValidationException> _emrServerlessValidationExceptionValue;

    private GetSessionEndpointAmazonEmrOperationsApiError(Optional<EmrServerlessInternalServerException> emrServerlessInternalServerExceptionValue,
        Optional<EmrServerlessResourceNotFoundException> emrServerlessResourceNotFoundExceptionValue,
        Optional<EmrServerlessValidationException> emrServerlessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _emrServerlessInternalServerExceptionValue = emrServerlessInternalServerExceptionValue;
        _emrServerlessResourceNotFoundExceptionValue = emrServerlessResourceNotFoundExceptionValue;
        _emrServerlessValidationExceptionValue = emrServerlessValidationExceptionValue;
    }

    private static GetSessionEndpointAmazonEmrOperationsApiError AsEmrServerlessInternalServerException(EmrServerlessInternalServerException value) =>
        new(Optional<EmrServerlessInternalServerException>.Some(value), default, default, default);

    private static GetSessionEndpointAmazonEmrOperationsApiError AsEmrServerlessResourceNotFoundException(EmrServerlessResourceNotFoundException value) =>
        new(default, Optional<EmrServerlessResourceNotFoundException>.Some(value), default, default);

    private static GetSessionEndpointAmazonEmrOperationsApiError AsEmrServerlessValidationException(EmrServerlessValidationException value) =>
        new(default, default, Optional<EmrServerlessValidationException>.Some(value), default);

    private static GetSessionEndpointAmazonEmrOperationsApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value) =>
        _emrServerlessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value) =>
        _emrServerlessResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value) =>
        _emrServerlessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EmrServerlessInternalServerException, TResult> onEmrServerlessInternalServerException,
        Func<EmrServerlessResourceNotFoundException, TResult> onEmrServerlessResourceNotFoundException,
        Func<EmrServerlessValidationException, TResult> onEmrServerlessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmrServerlessInternalServerException(
                out var emrServerlessInternalServerExceptionValue) => onEmrServerlessInternalServerException(
                emrServerlessInternalServerExceptionValue),
            _ when TryGetEmrServerlessResourceNotFoundException(
                out var emrServerlessResourceNotFoundExceptionValue) => onEmrServerlessResourceNotFoundException(
                emrServerlessResourceNotFoundExceptionValue),
            _ when TryGetEmrServerlessValidationException(
                out var emrServerlessValidationExceptionValue) => onEmrServerlessValidationException(
                emrServerlessValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetSessionEndpointAmazonEmrOperationsApiError)} holds no value.")
        };

    public void Match(Action<EmrServerlessInternalServerException> onEmrServerlessInternalServerException,
        Action<EmrServerlessResourceNotFoundException> onEmrServerlessResourceNotFoundException,
        Action<EmrServerlessValidationException> onEmrServerlessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetEmrServerlessInternalServerException(
            out var emrServerlessInternalServerExceptionValue)) onEmrServerlessInternalServerException(
            emrServerlessInternalServerExceptionValue);
        else if (TryGetEmrServerlessResourceNotFoundException(
            out var emrServerlessResourceNotFoundExceptionValue)) onEmrServerlessResourceNotFoundException(
            emrServerlessResourceNotFoundExceptionValue);
        else if (TryGetEmrServerlessValidationException(
            out var emrServerlessValidationExceptionValue)) onEmrServerlessValidationException(
            emrServerlessValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetSessionEndpointAmazonEmrOperationsApiError)} holds no value.");
    }

    private static Task<GetSessionEndpointAmazonEmrOperationsApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EmrServerlessValidationException>().As(AsEmrServerlessValidationException),
            404 => response.Json<EmrServerlessResourceNotFoundException>().As(AsEmrServerlessResourceNotFoundException),
            500 => response.Json<EmrServerlessInternalServerException>().As(AsEmrServerlessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetSessionEndpointAmazonEmrOperationsApiError> Response { get; } = new(Create);
}
