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
using AmazonCloudWan.Requests.ConnectPeers;

namespace AmazonCloudWan.Api;

public sealed class ConnectPeers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConnectPeers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a core network Connect peer for a specified core network connect attachment between a core network and an appliance. The peer address and transit gateway address must be the same IP address family (IPv4 or IPv6).
    /// </remarks>
    public Task<CreateConnectPeerResponse> CreateConnectPeer(CreateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-peers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectPeerResponse>(),
            CreateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConnectPeerResponse"/> of <see cref="CreateConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Creates a core network Connect peer for a specified core network connect attachment between a core network and an appliance. The peer address and transit gateway address must be the same IP address family (IPv4 or IPv6).
    /// </remarks>
    public Task<ApiResult<CreateConnectPeerResponse, CreateConnectPeerError>> CreateConnectPeerAsResult(CreateConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-peers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectPeerResponse>(),
            CreateConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Connect peer.
    /// </remarks>
    public Task<DeleteConnectPeerResponse> DeleteConnectPeer(DeleteConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-peers/{ConnectPeerId}"),
            [new TemplateParam("ConnectPeerId", request.ConnectPeerId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectPeerResponse>(),
            DeleteConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteConnectPeerResponse"/> of <see cref="DeleteConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Deletes a Connect peer.
    /// </remarks>
    public Task<ApiResult<DeleteConnectPeerResponse, DeleteConnectPeerError>> DeleteConnectPeerAsResult(DeleteConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-peers/{ConnectPeerId}"),
            [new TemplateParam("ConnectPeerId", request.ConnectPeerId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectPeerResponse>(),
            DeleteConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a core network Connect peer.
    /// </remarks>
    public Task<GetConnectPeerResponse> GetConnectPeer(GetConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-peers/{ConnectPeerId}"),
            [new TemplateParam("ConnectPeerId", request.ConnectPeerId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectPeerResponse>(),
            GetConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectPeerResponse"/> of <see cref="GetConnectPeerError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a core network Connect peer.
    /// </remarks>
    public Task<ApiResult<GetConnectPeerResponse, GetConnectPeerError>> GetConnectPeerAsResult(GetConnectPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-peers/{ConnectPeerId}"),
            [new TemplateParam("ConnectPeerId", request.ConnectPeerId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectPeerResponse>(),
            GetConnectPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connect Peers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConnectPeersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectPeersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of core network Connect peers.
    /// </remarks>
    public Task<ListConnectPeersResponse> ListConnectPeers(ListConnectPeersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-peers"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("connectAttachmentId", request.ConnectAttachmentId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectPeersResponse>(),
            ListConnectPeersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connect Peers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConnectPeersResponse"/> of <see cref="ListConnectPeersError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of core network Connect peers.
    /// </remarks>
    public Task<ApiResult<ListConnectPeersResponse, ListConnectPeersError>> ListConnectPeersAsResult(ListConnectPeersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-peers"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("connectAttachmentId", request.ConnectAttachmentId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectPeersResponse>(),
            ListConnectPeersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
