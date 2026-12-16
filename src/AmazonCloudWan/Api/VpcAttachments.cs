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
using AmazonCloudWan.Requests.VpcAttachments;

namespace AmazonCloudWan.Api;

public sealed class VpcAttachments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VpcAttachments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateVpcAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVpcAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a VPC attachment on an edge location of a core network.
    /// </remarks>
    public Task<CreateVpcAttachmentResponse> CreateVpcAttachment(CreateVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vpc-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcAttachmentResponse>(),
            CreateVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateVpcAttachmentResponse"/> of <see cref="CreateVpcAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Creates a VPC attachment on an edge location of a core network.
    /// </remarks>
    public Task<ApiResult<CreateVpcAttachmentResponse, CreateVpcAttachmentError>> CreateVpcAttachmentAsResult(CreateVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vpc-attachments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcAttachmentResponse>(),
            CreateVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetVpcAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVpcAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a VPC attachment.
    /// </remarks>
    public Task<GetVpcAttachmentResponse> GetVpcAttachment(GetVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vpc-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetVpcAttachmentResponse>(),
            GetVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetVpcAttachmentResponse"/> of <see cref="GetVpcAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a VPC attachment.
    /// </remarks>
    public Task<ApiResult<GetVpcAttachmentResponse, GetVpcAttachmentError>> GetVpcAttachmentAsResult(GetVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vpc-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetVpcAttachmentResponse>(),
            GetVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateVpcAttachmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateVpcAttachmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a VPC attachment.
    /// </remarks>
    public Task<UpdateVpcAttachmentResponse> UpdateVpcAttachment(UpdateVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vpc-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcAttachmentResponse>(),
            UpdateVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Vpc Attachment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateVpcAttachmentResponse"/> of <see cref="UpdateVpcAttachmentError"/> instance.</returns>
    /// <remarks>
    /// Updates a VPC attachment.
    /// </remarks>
    public Task<ApiResult<UpdateVpcAttachmentResponse, UpdateVpcAttachmentError>> UpdateVpcAttachmentAsResult(UpdateVpcAttachmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vpc-attachments/{AttachmentId}"),
            [new TemplateParam("AttachmentId", request.AttachmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcAttachmentResponse>(),
            UpdateVpcAttachmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
