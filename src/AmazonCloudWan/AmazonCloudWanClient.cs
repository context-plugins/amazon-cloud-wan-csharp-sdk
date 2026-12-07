using System.Net.Http;
using AmazonCloudWan.Api;
using AmazonCloudWan.Core;
using AmazonCloudWan.Core.Configuration;
using AmazonCloudWan.Core.Logging;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Network Manager. 3 operation(s).
/// </summary>
public sealed class AmazonCloudWanClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudWanClient(HttpClient httpClient, AmazonCloudWanClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudWanClient/2019-07-05 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-07-05"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUD_WAN_LOG"),
            "AmazonCloudWanClient",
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

    public ConnectPeerAssociations ConnectPeerAssociations =>
        field ??= new ConnectPeerAssociations(_rawClient, _server, _auth);

    public ConnectPeers ConnectPeers => field ??= new ConnectPeers(_rawClient, _server, _auth);

    public Connections Connections => field ??= new Connections(_rawClient, _server, _auth);

    public CoreNetworks CoreNetworks => field ??= new CoreNetworks(_rawClient, _server, _auth);

    public CustomerGatewayAssociations CustomerGatewayAssociations =>
        field ??= new CustomerGatewayAssociations(_rawClient, _server, _auth);

    public Devices Devices => field ??= new Devices(_rawClient, _server, _auth);

    public DirectConnectGatewayAttachments DirectConnectGatewayAttachments =>
        field ??= new DirectConnectGatewayAttachments(_rawClient, _server, _auth);

    public GlobalNetworks GlobalNetworks => field ??= new GlobalNetworks(_rawClient, _server, _auth);

    public LinkAssociations LinkAssociations => field ??= new LinkAssociations(_rawClient, _server, _auth);

    public Links Links => field ??= new Links(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ResourcePolicy ResourcePolicy => field ??= new ResourcePolicy(_rawClient, _server, _auth);

    public Sites Sites => field ??= new Sites(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TransitGatewayConnectPeerAssociations TransitGatewayConnectPeerAssociations =>
        field ??= new TransitGatewayConnectPeerAssociations(_rawClient, _server, _auth);

    public TransitGatewayRegistrations TransitGatewayRegistrations =>
        field ??= new TransitGatewayRegistrations(_rawClient, _server, _auth);

    public VpcAttachments VpcAttachments => field ??= new VpcAttachments(_rawClient, _server, _auth);
}
