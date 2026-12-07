using AmazonEmr.Core.Models;
using AmazonEmr.Servers;

namespace AmazonEmr;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonEmrAutoTerminationPolicyApi(string path) =>
        _options.DefaultAmazonEmrAutoTerminationPolicyApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonEmrEndpointsApi(string path) =>
        _options.DefaultAmazonEmrEndpointsApi.Resolve(_environment, path);
}
