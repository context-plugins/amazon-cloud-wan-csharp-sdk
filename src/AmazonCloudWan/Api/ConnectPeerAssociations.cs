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
using AmazonCloudWan.Requests.ConnectPeerAssociations;

namespace AmazonCloudWan.Api;

public sealed class ConnectPeerAssociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConnectPeerAssociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a core network Connect peer with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate core network Connect peers that have been created on a core network Connect attachment on a core network.
    /// </remarks>
    public Task<AssociateConnectPeerResponse> AssociateConnectPeer(AssociateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateConnectPeerResponse>(),
            AssociateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateConnectPeerResponse"/> of <see cref="AssociateConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Associates a core network Connect peer with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate core network Connect peers that have been created on a core network Connect attachment on a core network.
    /// </remarks>
    public Task<ApiResult<AssociateConnectPeerResponse, AssociateConnectPeerError>> AssociateConnectPeerAsResult(AssociateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateConnectPeerResponse>(),
            AssociateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a core network Connect peer from a device and a link.
    /// </remarks>
    public Task<DisassociateConnectPeerResponse> DisassociateConnectPeer(DisassociateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations/{ConnectPeerId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectPeerId", request.ConnectPeerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateConnectPeerResponse>(),
            DisassociateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateConnectPeerResponse"/> of <see cref="DisassociateConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a core network Connect peer from a device and a link.
    /// </remarks>
    public Task<ApiResult<DisassociateConnectPeerResponse, DisassociateConnectPeerError>> DisassociateConnectPeerAsResult(DisassociateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations/{ConnectPeerId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectPeerId", request.ConnectPeerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateConnectPeerResponse>(),
            DisassociateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Peer Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectPeerAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectPeerAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a core network Connect peer associations.
    /// </remarks>
    public Task<GetConnectPeerAssociationsResponse> GetConnectPeerAssociations(GetConnectPeerAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("connectPeerIds", request.ConnectPeerIds),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectPeerAssociationsResponse>(),
            GetConnectPeerAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Peer Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectPeerAssociationsResponse"/> of <see cref="GetConnectPeerAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a core network Connect peer associations.
    /// </remarks>
    public Task<ApiResult<GetConnectPeerAssociationsResponse, GetConnectPeerAssociationsError>> GetConnectPeerAssociationsAsResult(GetConnectPeerAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connect-peer-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("connectPeerIds", request.ConnectPeerIds),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectPeerAssociationsResponse>(),
            GetConnectPeerAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
