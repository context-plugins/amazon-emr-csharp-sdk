using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class CreateVirtualClusterError : ApiError
{
    private readonly Optional<EksRequestThrottledException> _eksRequestThrottledExceptionValue;

    private readonly Optional<EmrContainersInternalServerException> _emrContainersInternalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private CreateVirtualClusterError(Optional<EksRequestThrottledException> eksRequestThrottledExceptionValue,
        Optional<EmrContainersInternalServerException> emrContainersInternalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _eksRequestThrottledExceptionValue = eksRequestThrottledExceptionValue;
        _emrContainersInternalServerExceptionValue = emrContainersInternalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static CreateVirtualClusterError AsEksRequestThrottledException(EksRequestThrottledException value) =>
        new(Optional<EksRequestThrottledException>.Some(value), default, default, default);

    private static CreateVirtualClusterError AsEmrContainersInternalServerException(EmrContainersInternalServerException value) =>
        new(default, Optional<EmrContainersInternalServerException>.Some(value), default, default);

    private static CreateVirtualClusterError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static CreateVirtualClusterError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetEksRequestThrottledException([NotNullWhen(true)] out EksRequestThrottledException? value) =>
        _eksRequestThrottledExceptionValue.TryGetValue(out value);

    public bool TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value) =>
        _emrContainersInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EksRequestThrottledException, TResult> onEksRequestThrottledException,
        Func<EmrContainersInternalServerException, TResult> onEmrContainersInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEksRequestThrottledException(
                out var eksRequestThrottledExceptionValue) => onEksRequestThrottledException(
                eksRequestThrottledExceptionValue),
            _ when TryGetEmrContainersInternalServerException(
                out var emrContainersInternalServerExceptionValue) => onEmrContainersInternalServerException(
                emrContainersInternalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateVirtualClusterError)} holds no value.")
        };

    public void Match(Action<EksRequestThrottledException> onEksRequestThrottledException,
        Action<EmrContainersInternalServerException> onEmrContainersInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetEksRequestThrottledException(
            out var eksRequestThrottledExceptionValue)) onEksRequestThrottledException(
            eksRequestThrottledExceptionValue);
        else if (TryGetEmrContainersInternalServerException(
            out var emrContainersInternalServerExceptionValue)) onEmrContainersInternalServerException(
            emrContainersInternalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateVirtualClusterError)} holds no value.");
    }

    private static Task<CreateVirtualClusterError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<EksRequestThrottledException>().As(AsEksRequestThrottledException),
            500 => response.Json<EmrContainersInternalServerException>().As(AsEmrContainersInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateVirtualClusterError> Response { get; } = new(Create);
}
