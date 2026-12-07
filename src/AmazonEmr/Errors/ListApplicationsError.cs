using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;
using AmazonEmr.Models;

namespace AmazonEmr.Errors;

public sealed class ListApplicationsError : ApiError
{
    private readonly Optional<EmrServerlessInternalServerException> _emrServerlessInternalServerExceptionValue;

    private readonly Optional<EmrServerlessValidationException> _emrServerlessValidationExceptionValue;

    private ListApplicationsError(Optional<EmrServerlessInternalServerException> emrServerlessInternalServerExceptionValue,
        Optional<EmrServerlessValidationException> emrServerlessValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _emrServerlessInternalServerExceptionValue = emrServerlessInternalServerExceptionValue;
        _emrServerlessValidationExceptionValue = emrServerlessValidationExceptionValue;
    }

    private static ListApplicationsError AsEmrServerlessInternalServerException(EmrServerlessInternalServerException value) =>
        new(Optional<EmrServerlessInternalServerException>.Some(value), default, default);

    private static ListApplicationsError AsEmrServerlessValidationException(EmrServerlessValidationException value) =>
        new(default, Optional<EmrServerlessValidationException>.Some(value), default);

    private static ListApplicationsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value) =>
        _emrServerlessInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value) =>
        _emrServerlessValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EmrServerlessInternalServerException, TResult> onEmrServerlessInternalServerException,
        Func<EmrServerlessValidationException, TResult> onEmrServerlessValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmrServerlessInternalServerException(
                out var emrServerlessInternalServerExceptionValue) => onEmrServerlessInternalServerException(
                emrServerlessInternalServerExceptionValue),
            _ when TryGetEmrServerlessValidationException(
                out var emrServerlessValidationExceptionValue) => onEmrServerlessValidationException(
                emrServerlessValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListApplicationsError)} holds no value.")
        };

    public void Match(Action<EmrServerlessInternalServerException> onEmrServerlessInternalServerException,
        Action<EmrServerlessValidationException> onEmrServerlessValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetEmrServerlessInternalServerException(
            out var emrServerlessInternalServerExceptionValue)) onEmrServerlessInternalServerException(
            emrServerlessInternalServerExceptionValue);
        else if (TryGetEmrServerlessValidationException(
            out var emrServerlessValidationExceptionValue)) onEmrServerlessValidationException(
            emrServerlessValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListApplicationsError)} holds no value.");
    }

    private static Task<ListApplicationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EmrServerlessValidationException>().As(AsEmrServerlessValidationException),
            500 => response.Json<EmrServerlessInternalServerException>().As(AsEmrServerlessInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListApplicationsError> Response { get; } = new(Create);
}
