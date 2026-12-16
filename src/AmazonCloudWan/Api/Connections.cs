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
using AmazonCloudWan.Requests.Connections;

namespace AmazonCloudWan.Api;

public sealed class Connections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Connections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a connection between two devices. The devices can be a physical or virtual appliance that connects to a third-party appliance in a VPC, or a physical appliance that connects to another physical appliance in an on-premises network.
    /// </remarks>
    public Task<CreateConnectionResponse> CreateConnection(CreateConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connections"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectionResponse>(),
            CreateConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConnectionResponse"/> of <see cref="CreateConnectionError"/> instance.</returns>
    /// <remarks>
    /// Creates a connection between two devices. The devices can be a physical or virtual appliance that connects to a third-party appliance in a VPC, or a physical appliance that connects to another physical appliance in an on-premises network.
    /// </remarks>
    public Task<ApiResult<CreateConnectionResponse, CreateConnectionError>> CreateConnectionAsResult(CreateConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connections"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectionResponse>(),
            CreateConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified connection in your global network.
    /// </remarks>
    public Task<DeleteConnectionResponse> DeleteConnection(DeleteConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connections/{ConnectionId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectionId", request.ConnectionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectionResponse>(),
            DeleteConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteConnectionResponse"/> of <see cref="DeleteConnectionError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified connection in your global network.
    /// </remarks>
    public Task<ApiResult<DeleteConnectionResponse, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connections/{ConnectionId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectionId", request.ConnectionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConnectionResponse>(),
            DeleteConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about one or more of your connections in a global network.
    /// </remarks>
    public Task<GetConnectionsResponse> GetConnections(GetConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connections"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("connectionIds", request.ConnectionIds),
                new Param("deviceId", request.DeviceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectionsResponse>(),
            GetConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectionsResponse"/> of <see cref="GetConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Gets information about one or more of your connections in a global network.
    /// </remarks>
    public Task<ApiResult<GetConnectionsResponse, GetConnectionsError>> GetConnectionsAsResult(GetConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connections"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("connectionIds", request.ConnectionIds),
                new Param("deviceId", request.DeviceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectionsResponse>(),
            GetConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the information for an existing connection. To remove information for any of the parameters, specify an empty string.
    /// </remarks>
    public Task<UpdateConnectionResponse> UpdateConnection(UpdateConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/connections/{ConnectionId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectionId", request.ConnectionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConnectionResponse>(),
            UpdateConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateConnectionResponse"/> of <see cref="UpdateConnectionError"/> instance.</returns>
    /// <remarks>
    /// Updates the information for an existing connection. To remove information for any of the parameters, specify an empty string.
    /// </remarks>
    public Task<ApiResult<UpdateConnectionResponse, UpdateConnectionError>> UpdateConnectionAsResult(UpdateConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/connections/{ConnectionId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ConnectionId", request.ConnectionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConnectionResponse>(),
            UpdateConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
