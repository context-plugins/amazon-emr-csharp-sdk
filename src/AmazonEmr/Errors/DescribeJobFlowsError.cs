using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEmr.Core.ErrorResponse;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Errors;

public sealed class DescribeJobFlowsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DescribeJobFlowsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DescribeJobFlowsError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static DescribeJobFlowsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeJobFlowsError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeJobFlowsError)} holds no value.");
    }

    private static Task<DescribeJobFlowsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeJobFlowsError> Response { get; } = new(Create);
}
