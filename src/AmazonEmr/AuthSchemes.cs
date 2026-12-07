using AmazonEmr.Core;
using AmazonEmr.Core.Authentication;
using AmazonEmr.Core.Authentication.ApiKey;

namespace AmazonEmr;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEmrClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EMR_SIGV4"));
    }
}
