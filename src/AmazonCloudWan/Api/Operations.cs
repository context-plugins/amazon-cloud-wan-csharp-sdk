using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonCloudWan.Core;
using AmazonCloudWan.Core.ErrorResponse;
using AmazonCloudWan.Core.Exceptions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Core.Request;
using AmazonCloudWan.Core.Response;
using AmazonCloudWan.Errors;
using AmazonCloudWan.Models;
using AmazonCloudWan.Requests.Operations;

namespace AmazonCloudWan.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Accept Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts a core network attachment request. Once the attachment request is accepted by a core network owner, the attachment is created and connected to a core network.
    /// </remarks>
    public Task<AcceptAttachmentResponse> AcceptAttachment(AcceptAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attachments/{AttachmentId}/accept"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptAttachmentResponse>(),
            AcceptAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Accept Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AcceptAttachmentResponse"/> of <see cref="AcceptAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Accepts a core network attachment request. Once the attachment request is accepted by a core network owner, the attachment is created and connected to a core network.
    /// </remarks>
    public Task<ApiResult<AcceptAttachmentResponse, AcceptAttachmentError>> AcceptAttachmentAsResult(AcceptAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attachments/{AttachmentId}/accept"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptAttachmentResponse>(),
            AcceptAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connect Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConnectAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a core network Connect attachment from a specified core network attachment. A core network Connect attachment is a GRE-based tunnel attachment that you can use to establish a connection between a core network and an appliance. A core network Connect attachment uses an existing VPC attachment as the underlying transport mechanism.
    /// </remarks>
    public Task<CreateConnectAttachmentResponse> CreateConnectAttachment(CreateConnectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectAttachmentResponse>(),
            CreateConnectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connect Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConnectAttachmentResponse"/> of <see cref="CreateConnectAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Creates a core network Connect attachment from a specified core network attachment. A core network Connect attachment is a GRE-based tunnel attachment that you can use to establish a connection between a core network and an appliance. A core network Connect attachment uses an existing VPC attachment as the underlying transport mechanism.
    /// </remarks>
    public Task<ApiResult<CreateConnectAttachmentResponse, CreateConnectAttachmentError>> CreateConnectAttachmentAsResult(CreateConnectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectAttachmentResponse>(),
            CreateConnectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Core Network Prefix List Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCoreNetworkPrefixListAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCoreNetworkPrefixListAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an association between a core network and a prefix list for routing control.
    /// </remarks>
    public Task<CreateCoreNetworkPrefixListAssociationResponse> CreateCoreNetworkPrefixListAssociation(CreateCoreNetworkPrefixListAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prefix-list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreNetworkPrefixListAssociationResponse>(),
            CreateCoreNetworkPrefixListAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Core Network Prefix List Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCoreNetworkPrefixListAssociationResponse"/> of <see cref="CreateCoreNetworkPrefixListAssociationError"/> instance.</returns>
    /// <remarks>
    /// Creates an association between a core network and a prefix list for routing control.
    /// </remarks>
    public Task<ApiResult<CreateCoreNetworkPrefixListAssociationResponse, CreateCoreNetworkPrefixListAssociationError>> CreateCoreNetworkPrefixListAssociationAsResult(CreateCoreNetworkPrefixListAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prefix-list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreNetworkPrefixListAssociationResponse>(),
            CreateCoreNetworkPrefixListAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Site To Site Vpn Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSiteToSiteVpnAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSiteToSiteVpnAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Web Services site-to-site VPN attachment on an edge location of a core network.
    /// </remarks>
    public Task<CreateSiteToSiteVpnAttachmentResponse> CreateSiteToSiteVpnAttachment(CreateSiteToSiteVpnAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/site-to-site-vpn-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSiteToSiteVpnAttachmentResponse>(),
            CreateSiteToSiteVpnAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Site To Site Vpn Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSiteToSiteVpnAttachmentResponse"/> of <see cref="CreateSiteToSiteVpnAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon Web Services site-to-site VPN attachment on an edge location of a core network.
    /// </remarks>
    public Task<ApiResult<CreateSiteToSiteVpnAttachmentResponse, CreateSiteToSiteVpnAttachmentError>> CreateSiteToSiteVpnAttachmentAsResult(CreateSiteToSiteVpnAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/site-to-site-vpn-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSiteToSiteVpnAttachmentResponse>(),
            CreateSiteToSiteVpnAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Transit Gateway Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTransitGatewayPeeringResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTransitGatewayPeeringError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a transit gateway peering connection.
    /// </remarks>
    public Task<CreateTransitGatewayPeeringResponse> CreateTransitGatewayPeering(CreateTransitGatewayPeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/transit-gateway-peerings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTransitGatewayPeeringResponse>(),
            CreateTransitGatewayPeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Transit Gateway Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTransitGatewayPeeringResponse"/> of <see cref="CreateTransitGatewayPeeringError"/> instance.</returns>
    /// <remarks>
    /// Creates a transit gateway peering connection.
    /// </remarks>
    public Task<ApiResult<CreateTransitGatewayPeeringResponse, CreateTransitGatewayPeeringError>> CreateTransitGatewayPeeringAsResult(CreateTransitGatewayPeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/transit-gateway-peerings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTransitGatewayPeeringResponse>(),
            CreateTransitGatewayPeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Transit Gateway Route Table Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateTransitGatewayRouteTableAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTransitGatewayRouteTableAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a transit gateway route table attachment.
    /// </remarks>
    public Task<CreateTransitGatewayRouteTableAttachmentResponse> CreateTransitGatewayRouteTableAttachment(CreateTransitGatewayRouteTableAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/transit-gateway-route-table-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTransitGatewayRouteTableAttachmentResponse>(),
            CreateTransitGatewayRouteTableAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Transit Gateway Route Table Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateTransitGatewayRouteTableAttachmentResponse"/> of <see cref="CreateTransitGatewayRouteTableAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Creates a transit gateway route table attachment.
    /// </remarks>
    public Task<ApiResult<CreateTransitGatewayRouteTableAttachmentResponse, CreateTransitGatewayRouteTableAttachmentError>> CreateTransitGatewayRouteTableAttachmentAsResult(CreateTransitGatewayRouteTableAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/transit-gateway-route-table-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateTransitGatewayRouteTableAttachmentResponse>(),
            CreateTransitGatewayRouteTableAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an attachment. Supports all attachment types.
    /// </remarks>
    public Task<DeleteAttachmentResponse> DeleteAttachment(DeleteAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAttachmentResponse>(),
            DeleteAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAttachmentResponse"/> of <see cref="DeleteAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Deletes an attachment. Supports all attachment types.
    /// </remarks>
    public Task<ApiResult<DeleteAttachmentResponse, DeleteAttachmentError>> DeleteAttachmentAsResult(DeleteAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAttachmentResponse>(),
            DeleteAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCoreNetworkPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCoreNetworkPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a policy version from a core network. You can't delete the current LIVE policy.
    /// </remarks>
    public Task<DeleteCoreNetworkPolicyVersionResponse> DeleteCoreNetworkPolicyVersion(DeleteCoreNetworkPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkPolicyVersionResponse>(),
            DeleteCoreNetworkPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Core Network Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCoreNetworkPolicyVersionResponse"/> of <see cref="DeleteCoreNetworkPolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a policy version from a core network. You can't delete the current LIVE policy.
    /// </remarks>
    public Task<ApiResult<DeleteCoreNetworkPolicyVersionResponse, DeleteCoreNetworkPolicyVersionError>> DeleteCoreNetworkPolicyVersionAsResult(DeleteCoreNetworkPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCoreNetworkPolicyVersionResponse>(),
            DeleteCoreNetworkPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePeeringResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePeeringError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing peering connection.
    /// </remarks>
    public Task<DeletePeeringResponse> DeletePeering(DeletePeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/peerings/{PeeringId}"),
            [new TemplateParam("PeeringId", request.PeeringId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePeeringResponse>(),
            DeletePeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeletePeeringResponse"/> of <see cref="DeletePeeringError"/> instance.</returns>
    /// <remarks>
    /// Deletes an existing peering connection.
    /// </remarks>
    public Task<ApiResult<DeletePeeringResponse, DeletePeeringError>> DeletePeeringAsResult(DeletePeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/peerings/{PeeringId}"),
            [new TemplateParam("PeeringId", request.PeeringId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePeeringResponse>(),
            DeletePeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Core Network Change Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExecuteCoreNetworkChangeSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Executes a change set on your core network. Deploys changes globally based on the policy submitted..
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ExecuteCoreNetworkChangeSet(ExecuteCoreNetworkChangeSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-sets/{PolicyVersionId}/execute"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ExecuteCoreNetworkChangeSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute Core Network Change Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="ExecuteCoreNetworkChangeSetError"/> instance.</returns>
    /// <remarks>
    /// Executes a change set on your core network. Deploys changes globally based on the policy submitted..
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ExecuteCoreNetworkChangeSetError>> ExecuteCoreNetworkChangeSetAsResult(ExecuteCoreNetworkChangeSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-sets/{PolicyVersionId}/execute"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ExecuteCoreNetworkChangeSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a core network Connect attachment.
    /// </remarks>
    public Task<GetConnectAttachmentResponse> GetConnectAttachment(GetConnectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectAttachmentResponse>(),
            GetConnectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connect Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectAttachmentResponse"/> of <see cref="GetConnectAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a core network Connect attachment.
    /// </remarks>
    public Task<ApiResult<GetConnectAttachmentResponse, GetConnectAttachmentError>> GetConnectAttachmentAsResult(GetConnectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectAttachmentResponse>(),
            GetConnectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Change Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoreNetworkChangeEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoreNetworkChangeEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a core network change event.
    /// </remarks>
    public Task<GetCoreNetworkChangeEventsResponse> GetCoreNetworkChangeEvents(GetCoreNetworkChangeEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-events/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkChangeEventsResponse>(),
            GetCoreNetworkChangeEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Change Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCoreNetworkChangeEventsResponse"/> of <see cref="GetCoreNetworkChangeEventsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a core network change event.
    /// </remarks>
    public Task<ApiResult<GetCoreNetworkChangeEventsResponse, GetCoreNetworkChangeEventsError>> GetCoreNetworkChangeEventsAsResult(GetCoreNetworkChangeEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-events/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkChangeEventsResponse>(),
            GetCoreNetworkChangeEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Change Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoreNetworkChangeSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoreNetworkChangeSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a change set between the LIVE core network policy and a submitted policy.
    /// </remarks>
    public Task<GetCoreNetworkChangeSetResponse> GetCoreNetworkChangeSet(GetCoreNetworkChangeSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-sets/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkChangeSetResponse>(),
            GetCoreNetworkChangeSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Change Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCoreNetworkChangeSetResponse"/> of <see cref="GetCoreNetworkChangeSetError"/> instance.</returns>
    /// <remarks>
    /// Returns a change set between the LIVE core network policy and a submitted policy.
    /// </remarks>
    public Task<ApiResult<GetCoreNetworkChangeSetResponse, GetCoreNetworkChangeSetError>> GetCoreNetworkChangeSetAsResult(GetCoreNetworkChangeSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-change-sets/{PolicyVersionId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkChangeSetResponse>(),
            GetCoreNetworkChangeSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoreNetworkPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoreNetworkPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details about a core network policy. You can get details about your current live policy or any previous policy version.
    /// </remarks>
    public Task<GetCoreNetworkPolicyResponse> GetCoreNetworkPolicy(GetCoreNetworkPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("policyVersionId", request.PolicyVersionId), new Param("alias", request.Alias)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkPolicyResponse>(),
            GetCoreNetworkPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Network Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCoreNetworkPolicyResponse"/> of <see cref="GetCoreNetworkPolicyError"/> instance.</returns>
    /// <remarks>
    /// Returns details about a core network policy. You can get details about your current live policy or any previous policy version.
    /// </remarks>
    public Task<ApiResult<GetCoreNetworkPolicyResponse, GetCoreNetworkPolicyError>> GetCoreNetworkPolicyAsResult(GetCoreNetworkPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("policyVersionId", request.PolicyVersionId), new Param("alias", request.Alias)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreNetworkPolicyResponse>(),
            GetCoreNetworkPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resource Counts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkResourceCountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkResourceCountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the count of network resources, by resource type, for the specified global network.
    /// </remarks>
    public Task<GetNetworkResourceCountsResponse> GetNetworkResourceCounts(GetNetworkResourceCountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resource-count"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourceCountsResponse>(),
            GetNetworkResourceCountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resource Counts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkResourceCountsResponse"/> of <see cref="GetNetworkResourceCountsError"/> instance.</returns>
    /// <remarks>
    /// Gets the count of network resources, by resource type, for the specified global network.
    /// </remarks>
    public Task<ApiResult<GetNetworkResourceCountsResponse, GetNetworkResourceCountsError>> GetNetworkResourceCountsAsResult(GetNetworkResourceCountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resource-count"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourceCountsResponse>(),
            GetNetworkResourceCountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resource Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkResourceRelationshipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkResourceRelationshipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the network resource relationships for the specified global network.
    /// </remarks>
    public Task<GetNetworkResourceRelationshipsResponse> GetNetworkResourceRelationships(GetNetworkResourceRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resource-relationships"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourceRelationshipsResponse>(),
            GetNetworkResourceRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resource Relationships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkResourceRelationshipsResponse"/> of <see cref="GetNetworkResourceRelationshipsError"/> instance.</returns>
    /// <remarks>
    /// Gets the network resource relationships for the specified global network.
    /// </remarks>
    public Task<ApiResult<GetNetworkResourceRelationshipsResponse, GetNetworkResourceRelationshipsError>> GetNetworkResourceRelationshipsAsResult(GetNetworkResourceRelationshipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resource-relationships"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourceRelationshipsResponse>(),
            GetNetworkResourceRelationshipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkResourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the network resources for the specified global network. The results include information from the corresponding Describe call for the resource, minus any sensitive information such as pre-shared keys.
    /// </remarks>
    public Task<GetNetworkResourcesResponse> GetNetworkResources(GetNetworkResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resources"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourcesResponse>(),
            GetNetworkResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkResourcesResponse"/> of <see cref="GetNetworkResourcesError"/> instance.</returns>
    /// <remarks>
    /// Describes the network resources for the specified global network. The results include information from the corresponding Describe call for the resource, minus any sensitive information such as pre-shared keys.
    /// </remarks>
    public Task<ApiResult<GetNetworkResourcesResponse, GetNetworkResourcesError>> GetNetworkResourcesAsResult(GetNetworkResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resources"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkResourcesResponse>(),
            GetNetworkResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkRoutesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkRoutesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the network routes of the specified global network.
    /// </remarks>
    public Task<GetNetworkRoutesResponse> GetNetworkRoutes(GetNetworkRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-routes"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetNetworkRoutesResponse>(),
            GetNetworkRoutesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkRoutesResponse"/> of <see cref="GetNetworkRoutesError"/> instance.</returns>
    /// <remarks>
    /// Gets the network routes of the specified global network.
    /// </remarks>
    public Task<ApiResult<GetNetworkRoutesResponse, GetNetworkRoutesError>> GetNetworkRoutesAsResult(GetNetworkRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-routes"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetNetworkRoutesResponse>(),
            GetNetworkRoutesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Telemetry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkTelemetryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkTelemetryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the network telemetry of the specified global network.
    /// </remarks>
    public Task<GetNetworkTelemetryResponse> GetNetworkTelemetry(GetNetworkTelemetryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-telemetry"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkTelemetryResponse>(),
            GetNetworkTelemetryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Telemetry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkTelemetryResponse"/> of <see cref="GetNetworkTelemetryError"/> instance.</returns>
    /// <remarks>
    /// Gets the network telemetry of the specified global network.
    /// </remarks>
    public Task<ApiResult<GetNetworkTelemetryResponse, GetNetworkTelemetryError>> GetNetworkTelemetryAsResult(GetNetworkTelemetryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-telemetry"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("registeredGatewayArn", request.RegisteredGatewayArn),
                new Param("awsRegion", request.AwsRegion),
                new Param("accountId", request.AccountId),
                new Param("resourceType", request.ResourceType),
                new Param("resourceArn", request.ResourceArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetNetworkTelemetryResponse>(),
            GetNetworkTelemetryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Route Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRouteAnalysisResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRouteAnalysisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified route analysis.
    /// </remarks>
    public Task<GetRouteAnalysisResponse> GetRouteAnalysis(GetRouteAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/route-analyses/{RouteAnalysisId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("RouteAnalysisId", request.RouteAnalysisId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouteAnalysisResponse>(),
            GetRouteAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Route Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRouteAnalysisResponse"/> of <see cref="GetRouteAnalysisError"/> instance.</returns>
    /// <remarks>
    /// Gets information about the specified route analysis.
    /// </remarks>
    public Task<ApiResult<GetRouteAnalysisResponse, GetRouteAnalysisError>> GetRouteAnalysisAsResult(GetRouteAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/route-analyses/{RouteAnalysisId}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("RouteAnalysisId", request.RouteAnalysisId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRouteAnalysisResponse>(),
            GetRouteAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Site To Site Vpn Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSiteToSiteVpnAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSiteToSiteVpnAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a site-to-site VPN attachment.
    /// </remarks>
    public Task<GetSiteToSiteVpnAttachmentResponse> GetSiteToSiteVpnAttachment(GetSiteToSiteVpnAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/site-to-site-vpn-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSiteToSiteVpnAttachmentResponse>(),
            GetSiteToSiteVpnAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Site To Site Vpn Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSiteToSiteVpnAttachmentResponse"/> of <see cref="GetSiteToSiteVpnAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a site-to-site VPN attachment.
    /// </remarks>
    public Task<ApiResult<GetSiteToSiteVpnAttachmentResponse, GetSiteToSiteVpnAttachmentError>> GetSiteToSiteVpnAttachmentAsResult(GetSiteToSiteVpnAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/site-to-site-vpn-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSiteToSiteVpnAttachmentResponse>(),
            GetSiteToSiteVpnAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTransitGatewayPeeringResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTransitGatewayPeeringError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a transit gateway peer.
    /// </remarks>
    public Task<GetTransitGatewayPeeringResponse> GetTransitGatewayPeering(GetTransitGatewayPeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/transit-gateway-peerings/{PeeringId}"),
            [new TemplateParam("PeeringId", request.PeeringId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayPeeringResponse>(),
            GetTransitGatewayPeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Peering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTransitGatewayPeeringResponse"/> of <see cref="GetTransitGatewayPeeringError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a transit gateway peer.
    /// </remarks>
    public Task<ApiResult<GetTransitGatewayPeeringResponse, GetTransitGatewayPeeringError>> GetTransitGatewayPeeringAsResult(GetTransitGatewayPeeringRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/transit-gateway-peerings/{PeeringId}"),
            [new TemplateParam("PeeringId", request.PeeringId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayPeeringResponse>(),
            GetTransitGatewayPeeringError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Route Table Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTransitGatewayRouteTableAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTransitGatewayRouteTableAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a transit gateway route table attachment.
    /// </remarks>
    public Task<GetTransitGatewayRouteTableAttachmentResponse> GetTransitGatewayRouteTableAttachment(GetTransitGatewayRouteTableAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/transit-gateway-route-table-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayRouteTableAttachmentResponse>(),
            GetTransitGatewayRouteTableAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Route Table Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetTransitGatewayRouteTableAttachmentResponse"/> of <see cref="GetTransitGatewayRouteTableAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a transit gateway route table attachment.
    /// </remarks>
    public Task<ApiResult<GetTransitGatewayRouteTableAttachmentResponse, GetTransitGatewayRouteTableAttachmentError>> GetTransitGatewayRouteTableAttachmentAsResult(GetTransitGatewayRouteTableAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/transit-gateway-route-table-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTransitGatewayRouteTableAttachmentResponse>(),
            GetTransitGatewayRouteTableAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachment Nat Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAttachmentNatConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAttachmentNatConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the NAT configurations of core network attachments. You must specify either a core network ID or an attachment ID. Only the core network owner can list NAT configurations.
    /// </remarks>
    public Task<ListAttachmentNatConfigurationsResponse> ListAttachmentNatConfigurations(ListAttachmentNatConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nat-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAttachmentNatConfigurationsResponse>(),
            ListAttachmentNatConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachment Nat Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAttachmentNatConfigurationsResponse"/> of <see cref="ListAttachmentNatConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Returns the NAT configurations of core network attachments. You must specify either a core network ID or an attachment ID. Only the core network owner can list NAT configurations.
    /// </remarks>
    public Task<ApiResult<ListAttachmentNatConfigurationsResponse, ListAttachmentNatConfigurationsError>> ListAttachmentNatConfigurationsAsResult(ListAttachmentNatConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nat-configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAttachmentNatConfigurationsResponse>(),
            ListAttachmentNatConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachment Routing Policy Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAttachmentRoutingPolicyAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAttachmentRoutingPolicyAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the routing policy associations for attachments in a core network.
    /// </remarks>
    public Task<ListAttachmentRoutingPolicyAssociationsResponse> ListAttachmentRoutingPolicyAssociations(ListAttachmentRoutingPolicyAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-policy-label/core-network/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [
                new Param("attachmentId", request.AttachmentId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachmentRoutingPolicyAssociationsResponse>(),
            ListAttachmentRoutingPolicyAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachment Routing Policy Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAttachmentRoutingPolicyAssociationsResponse"/> of <see cref="ListAttachmentRoutingPolicyAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Lists the routing policy associations for attachments in a core network.
    /// </remarks>
    public Task<ApiResult<ListAttachmentRoutingPolicyAssociationsResponse, ListAttachmentRoutingPolicyAssociationsError>> ListAttachmentRoutingPolicyAssociationsAsResult(ListAttachmentRoutingPolicyAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-policy-label/core-network/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [
                new Param("attachmentId", request.AttachmentId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachmentRoutingPolicyAssociationsResponse>(),
            ListAttachmentRoutingPolicyAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAttachmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAttachmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of core network attachments.
    /// </remarks>
    public Task<ListAttachmentsResponse> ListAttachments(ListAttachmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attachments"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("attachmentType", request.AttachmentType),
                new Param("edgeLocation", request.EdgeLocation),
                new Param("state", request.State),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachmentsResponse>(),
            ListAttachmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Attachments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAttachmentsResponse"/> of <see cref="ListAttachmentsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of core network attachments.
    /// </remarks>
    public Task<ApiResult<ListAttachmentsResponse, ListAttachmentsError>> ListAttachmentsAsResult(ListAttachmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attachments"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("attachmentType", request.AttachmentType),
                new Param("edgeLocation", request.EdgeLocation),
                new Param("state", request.State),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAttachmentsResponse>(),
            ListAttachmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Policy Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoreNetworkPolicyVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoreNetworkPolicyVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of core network policy versions.
    /// </remarks>
    public Task<ListCoreNetworkPolicyVersionsResponse> ListCoreNetworkPolicyVersions(ListCoreNetworkPolicyVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworkPolicyVersionsResponse>(),
            ListCoreNetworkPolicyVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Policy Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoreNetworkPolicyVersionsResponse"/> of <see cref="ListCoreNetworkPolicyVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of core network policy versions.
    /// </remarks>
    public Task<ApiResult<ListCoreNetworkPolicyVersionsResponse, ListCoreNetworkPolicyVersionsError>> ListCoreNetworkPolicyVersionsAsResult(ListCoreNetworkPolicyVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworkPolicyVersionsResponse>(),
            ListCoreNetworkPolicyVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Prefix List Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoreNetworkPrefixListAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoreNetworkPrefixListAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the prefix list associations for a core network.
    /// </remarks>
    public Task<ListCoreNetworkPrefixListAssociationsResponse> ListCoreNetworkPrefixListAssociations(ListCoreNetworkPrefixListAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prefix-list/core-network/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [
                new Param("prefixListArn", request.PrefixListArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworkPrefixListAssociationsResponse>(),
            ListCoreNetworkPrefixListAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Prefix List Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoreNetworkPrefixListAssociationsResponse"/> of <see cref="ListCoreNetworkPrefixListAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Lists the prefix list associations for a core network.
    /// </remarks>
    public Task<ApiResult<ListCoreNetworkPrefixListAssociationsResponse, ListCoreNetworkPrefixListAssociationsError>> ListCoreNetworkPrefixListAssociationsAsResult(ListCoreNetworkPrefixListAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prefix-list/core-network/{CoreNetworkId}"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [
                new Param("prefixListArn", request.PrefixListArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreNetworkPrefixListAssociationsResponse>(),
            ListCoreNetworkPrefixListAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Routing Information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoreNetworkRoutingInformationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoreNetworkRoutingInformationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists routing information for a core network, including routes and their attributes.
    /// </remarks>
    public Task<ListCoreNetworkRoutingInformationResponse> ListCoreNetworkRoutingInformation(ListCoreNetworkRoutingInformationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-routing-information"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoreNetworkRoutingInformationResponse>(),
            ListCoreNetworkRoutingInformationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Network Routing Information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoreNetworkRoutingInformationResponse"/> of <see cref="ListCoreNetworkRoutingInformationError"/> instance.</returns>
    /// <remarks>
    /// Lists routing information for a core network, including routes and their attributes.
    /// </remarks>
    public Task<ApiResult<ListCoreNetworkRoutingInformationResponse, ListCoreNetworkRoutingInformationError>> ListCoreNetworkRoutingInformationAsResult(ListCoreNetworkRoutingInformationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-routing-information"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoreNetworkRoutingInformationResponse>(),
            ListCoreNetworkRoutingInformationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization Service Access Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOrganizationServiceAccessStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the status of the Service Linked Role (SLR) deployment for the accounts in a given Amazon Web Services Organization.
    /// </remarks>
    public Task<ListOrganizationServiceAccessStatusResponse> ListOrganizationServiceAccessStatus(ListOrganizationServiceAccessStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/organizations/service-access"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOrganizationServiceAccessStatusResponse>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization Service Access Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListOrganizationServiceAccessStatusResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Gets the status of the Service Linked Role (SLR) deployment for the accounts in a given Amazon Web Services Organization.
    /// </remarks>
    public Task<ApiResult<ListOrganizationServiceAccessStatusResponse, RawError>> ListOrganizationServiceAccessStatusAsResult(ListOrganizationServiceAccessStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/organizations/service-access"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOrganizationServiceAccessStatusResponse>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Peerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPeeringsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPeeringsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the peerings for a core network.
    /// </remarks>
    public Task<ListPeeringsResponse> ListPeerings(ListPeeringsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/peerings"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("peeringType", request.PeeringType),
                new Param("edgeLocation", request.EdgeLocation),
                new Param("state", request.State),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPeeringsResponse>(),
            ListPeeringsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Peerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPeeringsResponse"/> of <see cref="ListPeeringsError"/> instance.</returns>
    /// <remarks>
    /// Lists the peerings for a core network.
    /// </remarks>
    public Task<ApiResult<ListPeeringsResponse, ListPeeringsError>> ListPeeringsAsResult(ListPeeringsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/peerings"),
            [],
            [
                new Param("coreNetworkId", request.CoreNetworkId),
                new Param("peeringType", request.PeeringType),
                new Param("edgeLocation", request.EdgeLocation),
                new Param("state", request.State),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPeeringsResponse>(),
            ListPeeringsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Attachment Routing Policy Label
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutAttachmentRoutingPolicyLabelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAttachmentRoutingPolicyLabelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies a routing policy label to an attachment for traffic routing decisions.
    /// </remarks>
    public Task<PutAttachmentRoutingPolicyLabelResponse> PutAttachmentRoutingPolicyLabel(PutAttachmentRoutingPolicyLabelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-policy-label"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAttachmentRoutingPolicyLabelResponse>(),
            PutAttachmentRoutingPolicyLabelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Attachment Routing Policy Label
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutAttachmentRoutingPolicyLabelResponse"/> of <see cref="PutAttachmentRoutingPolicyLabelError"/> instance.</returns>
    /// <remarks>
    /// Applies a routing policy label to an attachment for traffic routing decisions.
    /// </remarks>
    public Task<ApiResult<PutAttachmentRoutingPolicyLabelResponse, PutAttachmentRoutingPolicyLabelError>> PutAttachmentRoutingPolicyLabelAsResult(PutAttachmentRoutingPolicyLabelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-policy-label"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAttachmentRoutingPolicyLabelResponse>(),
            PutAttachmentRoutingPolicyLabelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Core Network Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutCoreNetworkPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCoreNetworkPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and the submitted policy.
    /// </remarks>
    public Task<PutCoreNetworkPolicyResponse> PutCoreNetworkPolicy(PutCoreNetworkPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutCoreNetworkPolicyResponse>(),
            PutCoreNetworkPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Core Network Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutCoreNetworkPolicyResponse"/> of <see cref="PutCoreNetworkPolicyError"/> instance.</returns>
    /// <remarks>
    /// Creates a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and the submitted policy.
    /// </remarks>
    public Task<ApiResult<PutCoreNetworkPolicyResponse, PutCoreNetworkPolicyError>> PutCoreNetworkPolicyAsResult(PutCoreNetworkPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy"),
            [new TemplateParam("CoreNetworkId", request.CoreNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutCoreNetworkPolicyResponse>(),
            PutCoreNetworkPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RejectAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects a core network attachment request.
    /// </remarks>
    public Task<RejectAttachmentResponse> RejectAttachment(RejectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attachments/{AttachmentId}/reject"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RejectAttachmentResponse>(),
            RejectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RejectAttachmentResponse"/> of <see cref="RejectAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Rejects a core network attachment request.
    /// </remarks>
    public Task<ApiResult<RejectAttachmentResponse, RejectAttachmentError>> RejectAttachmentAsResult(RejectAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attachments/{AttachmentId}/reject"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RejectAttachmentResponse>(),
            RejectAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Attachment Routing Policy Label
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveAttachmentRoutingPolicyLabelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveAttachmentRoutingPolicyLabelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a routing policy label from an attachment.
    /// </remarks>
    public Task<RemoveAttachmentRoutingPolicyLabelResponse> RemoveAttachmentRoutingPolicyLabel(RemoveAttachmentRoutingPolicyLabelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-policy-label/core-network/{CoreNetworkId}/attachment/{AttachmentId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("AttachmentId", request.AttachmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveAttachmentRoutingPolicyLabelResponse>(),
            RemoveAttachmentRoutingPolicyLabelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Attachment Routing Policy Label
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveAttachmentRoutingPolicyLabelResponse"/> of <see cref="RemoveAttachmentRoutingPolicyLabelError"/> instance.</returns>
    /// <remarks>
    /// Removes a routing policy label from an attachment.
    /// </remarks>
    public Task<ApiResult<RemoveAttachmentRoutingPolicyLabelResponse, RemoveAttachmentRoutingPolicyLabelError>> RemoveAttachmentRoutingPolicyLabelAsResult(RemoveAttachmentRoutingPolicyLabelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/routing-policy-label/core-network/{CoreNetworkId}/attachment/{AttachmentId}"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("AttachmentId", request.AttachmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RemoveAttachmentRoutingPolicyLabelResponse>(),
            RemoveAttachmentRoutingPolicyLabelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore Core Network Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RestoreCoreNetworkPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RestoreCoreNetworkPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Restores a previous policy version as a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and restored policy.
    /// </remarks>
    public Task<RestoreCoreNetworkPolicyVersionResponse> RestoreCoreNetworkPolicyVersion(RestoreCoreNetworkPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions/{PolicyVersionId}/restore"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestoreCoreNetworkPolicyVersionResponse>(),
            RestoreCoreNetworkPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Restore Core Network Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RestoreCoreNetworkPolicyVersionResponse"/> of <see cref="RestoreCoreNetworkPolicyVersionError"/> instance.</returns>
    /// <remarks>
    /// Restores a previous policy version as a new, immutable version of a core network policy. A subsequent change set is created showing the differences between the LIVE policy and restored policy.
    /// </remarks>
    public Task<ApiResult<RestoreCoreNetworkPolicyVersionResponse, RestoreCoreNetworkPolicyVersionError>> RestoreCoreNetworkPolicyVersionAsResult(RestoreCoreNetworkPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/core-networks/{CoreNetworkId}/core-network-policy-versions/{PolicyVersionId}/restore"),
            [
                new TemplateParam("CoreNetworkId", request.CoreNetworkId),
                new TemplateParam("PolicyVersionId", request.PolicyVersionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<RestoreCoreNetworkPolicyVersionResponse>(),
            RestoreCoreNetworkPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Organization Service Access Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartOrganizationServiceAccessUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartOrganizationServiceAccessUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables the Network Manager service for an Amazon Web Services Organization. This can only be called by a management account within the organization.
    /// </remarks>
    public Task<StartOrganizationServiceAccessUpdateResponse> StartOrganizationServiceAccessUpdate(StartOrganizationServiceAccessUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/organizations/service-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartOrganizationServiceAccessUpdateResponse>(),
            StartOrganizationServiceAccessUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Organization Service Access Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartOrganizationServiceAccessUpdateResponse"/> of <see cref="StartOrganizationServiceAccessUpdateError"/> instance.</returns>
    /// <remarks>
    /// Enables the Network Manager service for an Amazon Web Services Organization. This can only be called by a management account within the organization.
    /// </remarks>
    public Task<ApiResult<StartOrganizationServiceAccessUpdateResponse, StartOrganizationServiceAccessUpdateError>> StartOrganizationServiceAccessUpdateAsResult(StartOrganizationServiceAccessUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/organizations/service-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartOrganizationServiceAccessUpdateResponse>(),
            StartOrganizationServiceAccessUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Route Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartRouteAnalysisResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartRouteAnalysisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts analyzing the routing path between the specified source and destination. For more information, see Route Analyzer.
    /// </remarks>
    public Task<StartRouteAnalysisResponse> StartRouteAnalysis(StartRouteAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/route-analyses"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartRouteAnalysisResponse>(),
            StartRouteAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Route Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartRouteAnalysisResponse"/> of <see cref="StartRouteAnalysisError"/> instance.</returns>
    /// <remarks>
    /// Starts analyzing the routing path between the specified source and destination. For more information, see Route Analyzer.
    /// </remarks>
    public Task<ApiResult<StartRouteAnalysisResponse, StartRouteAnalysisError>> StartRouteAnalysisAsResult(StartRouteAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/route-analyses"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartRouteAnalysisResponse>(),
            StartRouteAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Attachment Nat Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAttachmentNatConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAttachmentNatConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the NAT configuration of a core network attachment. You can enable or disable NAT gateway support, specify whether the core network installs system routes for the NAT CIDR blocks, and replace the NAT rules of the attachment. Specify at least one of NatGatewaySupport, NatSystemRouteSupport, or NatGatewayRules. Only the core network owner can update the NAT configuration of an attachment. The attachment must be in the AVAILABLE, PENDING_ATTACHMENT_ACCEPTANCE, or PENDING_TAG_ACCEPTANCE state. Changes are applied asynchronously, and the attachment is in the UPDATING state while they are applied. If the attachment is pending acceptance, the NAT configuration is stored and is applied after the attachment is accepted.
    /// </remarks>
    public Task<UpdateAttachmentNatConfigurationResponse> UpdateAttachmentNatConfiguration(UpdateAttachmentNatConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attachments/{AttachmentId}/nat-configuration"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAttachmentNatConfigurationResponse>(),
            UpdateAttachmentNatConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Attachment Nat Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAttachmentNatConfigurationResponse"/> of <see cref="UpdateAttachmentNatConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the NAT configuration of a core network attachment. You can enable or disable NAT gateway support, specify whether the core network installs system routes for the NAT CIDR blocks, and replace the NAT rules of the attachment. Specify at least one of NatGatewaySupport, NatSystemRouteSupport, or NatGatewayRules. Only the core network owner can update the NAT configuration of an attachment. The attachment must be in the AVAILABLE, PENDING_ATTACHMENT_ACCEPTANCE, or PENDING_TAG_ACCEPTANCE state. Changes are applied asynchronously, and the attachment is in the UPDATING state while they are applied. If the attachment is pending acceptance, the NAT configuration is stored and is applied after the attachment is accepted.
    /// </remarks>
    public Task<ApiResult<UpdateAttachmentNatConfigurationResponse, UpdateAttachmentNatConfigurationError>> UpdateAttachmentNatConfigurationAsResult(UpdateAttachmentNatConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/attachments/{AttachmentId}/nat-configuration"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAttachmentNatConfigurationResponse>(),
            UpdateAttachmentNatConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Resource Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateNetworkResourceMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNetworkResourceMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the resource metadata for the specified global network.
    /// </remarks>
    public Task<UpdateNetworkResourceMetadataResponse> UpdateNetworkResourceMetadata(UpdateNetworkResourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resources/{ResourceArn}/metadata"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ResourceArn", request.ResourceArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateNetworkResourceMetadataResponse>(),
            UpdateNetworkResourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Resource Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateNetworkResourceMetadataResponse"/> of <see cref="UpdateNetworkResourceMetadataError"/> instance.</returns>
    /// <remarks>
    /// Updates the resource metadata for the specified global network.
    /// </remarks>
    public Task<ApiResult<UpdateNetworkResourceMetadataResponse, UpdateNetworkResourceMetadataError>> UpdateNetworkResourceMetadataAsResult(UpdateNetworkResourceMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/network-resources/{ResourceArn}/metadata"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("ResourceArn", request.ResourceArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateNetworkResourceMetadataResponse>(),
            UpdateNetworkResourceMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
