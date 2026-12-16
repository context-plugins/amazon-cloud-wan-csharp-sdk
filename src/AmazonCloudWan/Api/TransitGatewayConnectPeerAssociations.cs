using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCloudWan.Core;
using AmazonCloudWan.Core.Exceptions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Core.Request;
using AmazonCloudWan.Core.Response;
using AmazonCloudWan.Errors;
using AmazonCloudWan.Models;
using AmazonCloudWan.Requests.TransitGatewayConnectPeerAssociations;

namespace AmazonCloudWan.Api;

public sealed class TransitGatewayConnectPeerAssociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TransitGatewayConnectPeerAssociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Transit Gateway Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateTransitGatewayConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateTransitGatewayConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a transit gateway Connect peer with a device, and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate transit gateway Connect peers that have been created on a transit gateway that's registered in your global network. You cannot associate a transit gateway Connect peer with more than one device and link.
    /// </remarks>
    public Task<AssociateTransitGatewayConnectPeerResponse> AssociateTransitGatewayConnectPeer(AssociateTransitGatewayConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateTransitGatewayConnectPeerResponse>(),
            AssociateTransitGatewayConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Transit Gateway Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateTransitGatewayConnectPeerResponse"/> of <see cref="AssociateTransitGatewayConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Associates a transit gateway Connect peer with a device, and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate transit gateway Connect peers that have been created on a transit gateway that's registered in your global network. You cannot associate a transit gateway Connect peer with more than one device and link.
    /// </remarks>
    public Task<ApiResult<AssociateTransitGatewayConnectPeerResponse, AssociateTransitGatewayConnectPeerError>> AssociateTransitGatewayConnectPeerAsResult(AssociateTransitGatewayConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateTransitGatewayConnectPeerResponse>(),
            AssociateTransitGatewayConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Transit Gateway Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateTransitGatewayConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateTransitGatewayConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a transit gateway Connect peer from a device and link.
    /// </remarks>
    public Task<DisassociateTransitGatewayConnectPeerResponse> DisassociateTransitGatewayConnectPeer(DisassociateTransitGatewayConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations/{TransitGatewayConnectPeerArn}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("TransitGatewayConnectPeerArn", request.TransitGatewayConnectPeerArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateTransitGatewayConnectPeerResponse>(),
            DisassociateTransitGatewayConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Transit Gateway Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateTransitGatewayConnectPeerResponse"/> of <see cref="DisassociateTransitGatewayConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a transit gateway Connect peer from a device and link.
    /// </remarks>
    public Task<ApiResult<DisassociateTransitGatewayConnectPeerResponse, DisassociateTransitGatewayConnectPeerError>> DisassociateTransitGatewayConnectPeerAsResult(DisassociateTransitGatewayConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations/{TransitGatewayConnectPeerArn}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("TransitGatewayConnectPeerArn", request.TransitGatewayConnectPeerArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateTransitGatewayConnectPeerResponse>(),
            DisassociateTransitGatewayConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Connect Peer Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTransitGatewayConnectPeerAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTransitGatewayConnectPeerAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about one or more of your transit gateway Connect peer associations in a global network.
    /// </remarks>
    public Task<GetTransitGatewayConnectPeerAssociationsResponse> GetTransitGatewayConnectPeerAssociations(GetTransitGatewayConnectPeerAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("transitGatewayConnectPeerArns", request.TransitGatewayConnectPeerArns),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayConnectPeerAssociationsResponse>(),
            GetTransitGatewayConnectPeerAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Connect Peer Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTransitGatewayConnectPeerAssociationsResponse"/> of <see cref="GetTransitGatewayConnectPeerAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Gets information about one or more of your transit gateway Connect peer associations in a global network.
    /// </remarks>
    public Task<ApiResult<GetTransitGatewayConnectPeerAssociationsResponse, GetTransitGatewayConnectPeerAssociationsError>> GetTransitGatewayConnectPeerAssociationsAsResult(GetTransitGatewayConnectPeerAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/transit-gateway-connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("transitGatewayConnectPeerArns", request.TransitGatewayConnectPeerArns),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayConnectPeerAssociationsResponse>(),
            GetTransitGatewayConnectPeerAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
