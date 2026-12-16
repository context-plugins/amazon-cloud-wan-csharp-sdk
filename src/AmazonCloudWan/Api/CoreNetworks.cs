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
using AmazonCloudWan.Requests.CoreNetworks;

namespace AmazonCloudWan.Api;

public sealed class CoreNetworks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CoreNetworks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCoreNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCoreNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a core network as part of your global network, and optionally, with a core network policy.
    /// </remarks>
    public Task<CreateCoreNetworkResponse> CreateCoreNetwork(CreateCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreNetworkResponse>(),
            CreateCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCoreNetworkResponse"/> of <see cref="CreateCoreNetworkError"/> instance.</returns>
    /// <remarks>
    /// Creates a core network as part of your global network, and optionally, with a core network policy.
    /// </remarks>
    public Task<ApiResult<CreateCoreNetworkResponse, CreateCoreNetworkError>> CreateCoreNetworkAsResult(CreateCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreNetworkResponse>(),
            CreateCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCoreNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCoreNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a core network along with all core network policies. This can only be done if there are no attachments on a core network.
    /// </remarks>
    public Task<DeleteCoreNetworkResponse> DeleteCoreNetwork(DeleteCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkResponse>(),
            DeleteCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCoreNetworkResponse"/> of <see cref="DeleteCoreNetworkError"/> instance.</returns>
    /// <remarks>
    /// Deletes a core network along with all core network policies. This can only be done if there are no attachments on a core network.
    /// </remarks>
    public Task<ApiResult<DeleteCoreNetworkResponse, DeleteCoreNetworkError>> DeleteCoreNetworkAsResult(DeleteCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkResponse>(),
            DeleteCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network Prefix List Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCoreNetworkPrefixListAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCoreNetworkPrefixListAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an association between a core network and a prefix list.
    /// </remarks>
    public Task<DeleteCoreNetworkPrefixListAssociationResponse> DeleteCoreNetworkPrefixListAssociation(DeleteCoreNetworkPrefixListAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prefix-list/{PrefixListArn}/core-network/{CoreNetworkId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PrefixListArn", request.PrefixListArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkPrefixListAssociationResponse>(),
            DeleteCoreNetworkPrefixListAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network Prefix List Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCoreNetworkPrefixListAssociationResponse"/> of <see cref="DeleteCoreNetworkPrefixListAssociationError"/> instance.</returns>
    /// <remarks>
    /// Deletes an association between a core network and a prefix list.
    /// </remarks>
    public Task<ApiResult<DeleteCoreNetworkPrefixListAssociationResponse, DeleteCoreNetworkPrefixListAssociationError>> DeleteCoreNetworkPrefixListAssociationAsResult(DeleteCoreNetworkPrefixListAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prefix-list/{PrefixListArn}/core-network/{CoreNetworkId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PrefixListArn", request.PrefixListArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkPrefixListAssociationResponse>(),
            DeleteCoreNetworkPrefixListAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoreNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoreNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the LIVE policy for a core network.
    /// </remarks>
    public Task<GetCoreNetworkResponse> GetCoreNetwork(GetCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkResponse>(),
            GetCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCoreNetworkResponse"/> of <see cref="GetCoreNetworkError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the LIVE policy for a core network.
    /// </remarks>
    public Task<ApiResult<GetCoreNetworkResponse, GetCoreNetworkError>> GetCoreNetworkAsResult(GetCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkResponse>(),
            GetCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Networks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoreNetworksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoreNetworksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of owned and shared core networks.
    /// </remarks>
    public Task<ListCoreNetworksResponse> ListCoreNetworks(ListCoreNetworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworksResponse>(),
            ListCoreNetworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Networks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoreNetworksResponse"/> of <see cref="ListCoreNetworksError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of owned and shared core networks.
    /// </remarks>
    public Task<ApiResult<ListCoreNetworksResponse, ListCoreNetworksError>> ListCoreNetworksAsResult(ListCoreNetworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworksResponse>(),
            ListCoreNetworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCoreNetworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCoreNetworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the description of a core network.
    /// </remarks>
    public Task<UpdateCoreNetworkResponse> UpdateCoreNetwork(UpdateCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCoreNetworkResponse>(),
            UpdateCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Core Network
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCoreNetworkResponse"/> of <see cref="UpdateCoreNetworkError"/> instance.</returns>
    /// <remarks>
    /// Updates the description of a core network.
    /// </remarks>
    public Task<ApiResult<UpdateCoreNetworkResponse, UpdateCoreNetworkError>> UpdateCoreNetworkAsResult(UpdateCoreNetworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCoreNetworkResponse>(),
            UpdateCoreNetworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
