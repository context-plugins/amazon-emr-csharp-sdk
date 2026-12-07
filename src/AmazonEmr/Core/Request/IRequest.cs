using System.Net.Http;

namespace AmazonEmr.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
