using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using AmazonEmr.Core.Hooks;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }

    public TimeSpan? Timeout { get; init; }

    public int? MaxRetries { get; init; }
}
