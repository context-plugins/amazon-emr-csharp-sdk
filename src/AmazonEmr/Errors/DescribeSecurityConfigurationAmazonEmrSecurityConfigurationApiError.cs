using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError : ApiError
{
    private readonly Optional<EmrContainersInternalServerException> _emrContainersInternalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError(Optional<EmrContainersInternalServerException> emrContainersInternalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _emrContainersInternalServerExceptionValue = emrContainersInternalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsEmrContainersInternalServerException(EmrContainersInternalServerException value) =>
        new(Optional<EmrContainersInternalServerException>.Some(value), default, default);

    private static DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, Optional<ResourceNotFoundException>.Some(value), default);

    private static DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value) =>
        _emrContainersInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EmrContainersInternalServerException, TResult> onEmrContainersInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmrContainersInternalServerException(
                out var emrContainersInternalServerExceptionValue) => onEmrContainersInternalServerException(
                emrContainersInternalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError)} holds no value.")
        };

    public void Match(Action<EmrContainersInternalServerException> onEmrContainersInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetEmrContainersInternalServerException(
            out var emrContainersInternalServerExceptionValue)) onEmrContainersInternalServerException(
            emrContainersInternalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError)} holds no value.");
    }

    private static Task<DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            500 => response.Json<EmrContainersInternalServerException>().As(AsEmrContainersInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError> Response { get; } = new(
        Create);
}
