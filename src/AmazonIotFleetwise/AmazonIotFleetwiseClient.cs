using System.Net.Http;
using AmazonIotFleetwise.Api;
using AmazonIotFleetwise.Core;
using AmazonIotFleetwise.Core.Configuration;
using AmazonIotFleetwise.Core.Logging;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise;

/// <summary>
/// Generated from AWS's published Smithy model for AWS IoT FleetWise. 50 operation(s).
/// </summary>
public sealed class AmazonIotFleetwiseClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIotFleetwiseClient(HttpClient httpClient, AmazonIotFleetwiseClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIotFleetwiseClient/2021-06-17 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2021-06-17"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IOT_FLEETWISE_LOG"),
            "AmazonIotFleetwiseClient",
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

    public AwsIotFleetwise AwsIotFleetwise => field ??= new AwsIotFleetwise(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public StateTemplate StateTemplate => field ??= new StateTemplate(_rawClient, _server, _auth);
}
