using AmazonEmr.Servers;

namespace AmazonEmr;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonEmrAutoTerminationPolicyApiOptions DefaultAmazonEmrAutoTerminationPolicyApi { get; set; } = new();
    public DefaultAmazonEmrEndpointsApiOptions DefaultAmazonEmrEndpointsApi { get; set; } = new();
}
