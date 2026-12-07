using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class GetManagedEndpointSessionCredentialsError : ApiError
{
    private readonly Optional<EmrContainersInternalServerException> _emrContainersInternalServerExceptionValue;

    private readonly Optional<RequestThrottledException> _requestThrottledExceptionValue;

    private GetManagedEndpointSessionCredentialsError(Optional<EmrContainersInternalServerException> emrContainersInternalServerExceptionValue,
        Optional<RequestThrottledException> requestThrottledExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _emrContainersInternalServerExceptionValue = emrContainersInternalServerExceptionValue;
        _requestThrottledExceptionValue = requestThrottledExceptionValue;
    }

    private static GetManagedEndpointSessionCredentialsError AsEmrContainersInternalServerException(EmrContainersInternalServerException value) =>
        new(Optional<EmrContainersInternalServerException>.Some(value), default, default);

    private static GetManagedEndpointSessionCredentialsError AsRequestThrottledException(RequestThrottledException value) =>
        new(default, Optional<RequestThrottledException>.Some(value), default);

    private static GetManagedEndpointSessionCredentialsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value) =>
        _emrContainersInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetRequestThrottledException([NotNullWhen(true)] out RequestThrottledException? value) =>
        _requestThrottledExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EmrContainersInternalServerException, TResult> onEmrContainersInternalServerException,
        Func<RequestThrottledException, TResult> onRequestThrottledException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmrContainersInternalServerException(
                out var emrContainersInternalServerExceptionValue) => onEmrContainersInternalServerException(
                emrContainersInternalServerExceptionValue),
            _ when TryGetRequestThrottledException(
                out var requestThrottledExceptionValue) => onRequestThrottledException(requestThrottledExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetManagedEndpointSessionCredentialsError)} holds no value.")
        };

    public void Match(Action<EmrContainersInternalServerException> onEmrContainersInternalServerException,
        Action<RequestThrottledException> onRequestThrottledException,
        Action<RawError> otherwise)
    {
        if (TryGetEmrContainersInternalServerException(
            out var emrContainersInternalServerExceptionValue)) onEmrContainersInternalServerException(
            emrContainersInternalServerExceptionValue);
        else if (TryGetRequestThrottledException(out var requestThrottledExceptionValue)) onRequestThrottledException(
            requestThrottledExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetManagedEndpointSessionCredentialsError)} holds no value.");
    }

    private static Task<GetManagedEndpointSessionCredentialsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RequestThrottledException>().As(AsRequestThrottledException),
            500 => response.Json<EmrContainersInternalServerException>().As(AsEmrContainersInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetManagedEndpointSessionCredentialsError> Response { get; } = new(Create);
}
