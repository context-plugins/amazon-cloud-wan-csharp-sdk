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
using AmazonCloudWan.Requests.GlobalNetworks;

namespace AmazonCloudWan.Api;

public sealed class GlobalNetworks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GlobalNetworks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGlobalNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGlobalNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new, empty global network.
    /// </remarks>
    public Task<CreateGlobalNetworkResponse> CreateGlobalNetwork(CreateGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGlobalNetworkResponse>(),
            CreateGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateGlobalNetworkResponse"/> of <see cref="CreateGlobalNetworkError"/> instance.</returns>
    /// <remarks>
    /// Creates a new, empty global network.
    /// </remarks>
    public Task<ApiResult<CreateGlobalNetworkResponse, CreateGlobalNetworkError>> CreateGlobalNetworkAsResult(CreateGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGlobalNetworkResponse>(),
            CreateGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteGlobalNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGlobalNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing global network. You must first delete all global network objects (devices, links, and sites), deregister all transit gateways, and delete any core networks.
    /// </remarks>
    public Task<DeleteGlobalNetworkResponse> DeleteGlobalNetwork(DeleteGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGlobalNetworkResponse>(),
            DeleteGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteGlobalNetworkResponse"/> of <see cref="DeleteGlobalNetworkError"/> instance.</returns>
    /// <remarks>
    /// Deletes an existing global network. You must first delete all global network objects (devices, links, and sites), deregister all transit gateways, and delete any core networks.
    /// </remarks>
    public Task<ApiResult<DeleteGlobalNetworkResponse, DeleteGlobalNetworkError>> DeleteGlobalNetworkAsResult(DeleteGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGlobalNetworkResponse>(),
            DeleteGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Global Networks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeGlobalNetworksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeGlobalNetworksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes one or more global networks. By default, all global networks are described. To describe the objects in your global network, you must use the appropriate Get* action. For example, to list the transit gateways in your global network, use GetTransitGatewayRegistrations.
    /// </remarks>
    public Task<DescribeGlobalNetworksResponse> DescribeGlobalNetworks(DescribeGlobalNetworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks"),
            [],
            [
                new Param("globalNetworkIds", request.GlobalNetworkIds),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGlobalNetworksResponse>(),
            DescribeGlobalNetworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Global Networks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeGlobalNetworksResponse"/> of <see cref="DescribeGlobalNetworksError"/> instance.</returns>
    /// <remarks>
    /// Describes one or more global networks. By default, all global networks are described. To describe the objects in your global network, you must use the appropriate Get* action. For example, to list the transit gateways in your global network, use GetTransitGatewayRegistrations.
    /// </remarks>
    public Task<ApiResult<DescribeGlobalNetworksResponse, DescribeGlobalNetworksError>> DescribeGlobalNetworksAsResult(DescribeGlobalNetworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks"),
            [],
            [
                new Param("globalNetworkIds", request.GlobalNetworkIds),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeGlobalNetworksResponse>(),
            DescribeGlobalNetworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGlobalNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGlobalNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing global network. To remove information for any of the parameters, specify an empty string.
    /// </remarks>
    public Task<UpdateGlobalNetworkResponse> UpdateGlobalNetwork(UpdateGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGlobalNetworkResponse>(),
            UpdateGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Global Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateGlobalNetworkResponse"/> of <see cref="UpdateGlobalNetworkError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing global network. To remove information for any of the parameters, specify an empty string.
    /// </remarks>
    public Task<ApiResult<UpdateGlobalNetworkResponse, UpdateGlobalNetworkError>> UpdateGlobalNetworkAsResult(UpdateGlobalNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGlobalNetworkResponse>(),
            UpdateGlobalNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
