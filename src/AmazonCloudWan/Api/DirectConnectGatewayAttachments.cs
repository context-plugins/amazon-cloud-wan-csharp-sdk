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
using AmazonCloudWan.Requests.DirectConnectGatewayAttachments;

namespace AmazonCloudWan.Api;

public sealed class DirectConnectGatewayAttachments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DirectConnectGatewayAttachments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDirectConnectGatewayAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDirectConnectGatewayAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Web Services Direct Connect gateway attachment
    /// </remarks>
    public Task<CreateDirectConnectGatewayAttachmentResponse> CreateDirectConnectGatewayAttachment(CreateDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/direct-connect-gateway-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDirectConnectGatewayAttachmentResponse>(),
            CreateDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDirectConnectGatewayAttachmentResponse"/> of <see cref="CreateDirectConnectGatewayAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon Web Services Direct Connect gateway attachment
    /// </remarks>
    public Task<ApiResult<CreateDirectConnectGatewayAttachmentResponse, CreateDirectConnectGatewayAttachmentError>> CreateDirectConnectGatewayAttachmentAsResult(CreateDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/direct-connect-gateway-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDirectConnectGatewayAttachmentResponse>(),
            CreateDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDirectConnectGatewayAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDirectConnectGatewayAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specific Amazon Web Services Direct Connect gateway attachment.
    /// </remarks>
    public Task<GetDirectConnectGatewayAttachmentResponse> GetDirectConnectGatewayAttachment(GetDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/direct-connect-gateway-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDirectConnectGatewayAttachmentResponse>(),
            GetDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDirectConnectGatewayAttachmentResponse"/> of <see cref="GetDirectConnectGatewayAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a specific Amazon Web Services Direct Connect gateway attachment.
    /// </remarks>
    public Task<ApiResult<GetDirectConnectGatewayAttachmentResponse, GetDirectConnectGatewayAttachmentError>> GetDirectConnectGatewayAttachmentAsResult(GetDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/direct-connect-gateway-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDirectConnectGatewayAttachmentResponse>(),
            GetDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDirectConnectGatewayAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDirectConnectGatewayAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the edge locations associated with an Amazon Web Services Direct Connect gateway attachment.
    /// </remarks>
    public Task<UpdateDirectConnectGatewayAttachmentResponse> UpdateDirectConnectGatewayAttachment(UpdateDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/direct-connect-gateway-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDirectConnectGatewayAttachmentResponse>(),
            UpdateDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Direct Connect Gateway Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDirectConnectGatewayAttachmentResponse"/> of <see cref="UpdateDirectConnectGatewayAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Updates the edge locations associated with an Amazon Web Services Direct Connect gateway attachment.
    /// </remarks>
    public Task<ApiResult<UpdateDirectConnectGatewayAttachmentResponse, UpdateDirectConnectGatewayAttachmentError>> UpdateDirectConnectGatewayAttachmentAsResult(UpdateDirectConnectGatewayAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/direct-connect-gateway-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDirectConnectGatewayAttachmentResponse>(),
            UpdateDirectConnectGatewayAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
