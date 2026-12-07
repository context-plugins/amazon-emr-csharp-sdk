using System.Net.Http;
using AmazonEmr.Api;
using AmazonEmr.Core;
using AmazonEmr.Core.Configuration;
using AmazonEmr.Core.Logging;
using AmazonEmr.Core.Models;

namespace AmazonEmr;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon EMR. 5 operation(s).
/// </summary>
public sealed class AmazonEmrClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEmrClient(HttpClient httpClient, AmazonEmrClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEmrClient/2009-03-31 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2009-03-31"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EMR_LOG"),
            "AmazonEmrClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public AutoTerminationPolicyApi AutoTerminationPolicyApi =>
        field ??= new AutoTerminationPolicyApi(_rawClient, _server, _auth);

    public Clusters Clusters => field ??= new Clusters(_rawClient, _server, _auth);

    public Endpoints Endpoints => field ??= new Endpoints(_rawClient, _server, _auth);

    public InstanceFleetApi InstanceFleetApi => field ??= new InstanceFleetApi(_rawClient, _server, _auth);

    public InstanceGroupApi InstanceGroupApi => field ??= new InstanceGroupApi(_rawClient, _server, _auth);

    public JobTemplates JobTemplates => field ??= new JobTemplates(_rawClient, _server, _auth);

    public Jobruns Jobruns => field ??= new Jobruns(_rawClient, _server, _auth);

    public ManagedScalingPolicyApi ManagedScalingPolicyApi =>
        field ??= new ManagedScalingPolicyApi(_rawClient, _server, _auth);

    public NotebookExecutionApi NotebookExecutionApi => field ??= new NotebookExecutionApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public SecurityConfigurationApi SecurityConfigurationApi =>
        field ??= new SecurityConfigurationApi(_rawClient, _server, _auth);

    public SessionApi SessionApi => field ??= new SessionApi(_rawClient, _server, _auth);

    public StepApi StepApi => field ??= new StepApi(_rawClient, _server, _auth);

    public StudioApi StudioApi => field ??= new StudioApi(_rawClient, _server, _auth);

    public StudioSessionMapping StudioSessionMapping => field ??= new StudioSessionMapping(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public VirtualClusters VirtualClusters => field ??= new VirtualClusters(_rawClient, _server, _auth);
}
