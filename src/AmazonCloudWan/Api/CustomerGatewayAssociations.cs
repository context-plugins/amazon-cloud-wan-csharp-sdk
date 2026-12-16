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
using AmazonCloudWan.Requests.CustomerGatewayAssociations;

namespace AmazonCloudWan.Api;

public sealed class CustomerGatewayAssociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomerGatewayAssociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Customer Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateCustomerGatewayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateCustomerGatewayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a customer gateway with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate customer gateways that are connected to a VPN attachment on a transit gateway or core network registered in your global network. When you register a transit gateway or core network, customer gateways that are connected to the transit gateway are automatically included in the global network. To list customer gateways that are connected to a transit gateway, use the DescribeVpnConnections EC2 API and filter by transit-gateway-id. You cannot associate a customer gateway with more than one device and link.
    /// </remarks>
    public Task<AssociateCustomerGatewayResponse> AssociateCustomerGateway(AssociateCustomerGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateCustomerGatewayResponse>(),
            AssociateCustomerGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Customer Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateCustomerGatewayResponse"/> of <see cref="AssociateCustomerGatewayError"/> instance.</returns>
    /// <remarks>
    /// Associates a customer gateway with a device and optionally, with a link. If you specify a link, it must be associated with the specified device. You can only associate customer gateways that are connected to a VPN attachment on a transit gateway or core network registered in your global network. When you register a transit gateway or core network, customer gateways that are connected to the transit gateway are automatically included in the global network. To list customer gateways that are connected to a transit gateway, use the DescribeVpnConnections EC2 API and filter by transit-gateway-id. You cannot associate a customer gateway with more than one device and link.
    /// </remarks>
    public Task<ApiResult<AssociateCustomerGatewayResponse, AssociateCustomerGatewayError>> AssociateCustomerGatewayAsResult(AssociateCustomerGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateCustomerGatewayResponse>(),
            AssociateCustomerGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Customer Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateCustomerGatewayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateCustomerGatewayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a customer gateway from a device and a link.
    /// </remarks>
    public Task<DisassociateCustomerGatewayResponse> DisassociateCustomerGateway(DisassociateCustomerGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations/{CustomerGatewayArn}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("CustomerGatewayArn", request.CustomerGatewayArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateCustomerGatewayResponse>(),
            DisassociateCustomerGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Customer Gateway
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateCustomerGatewayResponse"/> of <see cref="DisassociateCustomerGatewayError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a customer gateway from a device and a link.
    /// </remarks>
    public Task<ApiResult<DisassociateCustomerGatewayResponse, DisassociateCustomerGatewayError>> DisassociateCustomerGatewayAsResult(DisassociateCustomerGatewayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations/{CustomerGatewayArn}"),
            [
                new TemplateParam("GlobalNetworkId", request.GlobalNetworkId),
                new TemplateParam("CustomerGatewayArn", request.CustomerGatewayArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateCustomerGatewayResponse>(),
            DisassociateCustomerGatewayError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Customer Gateway Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCustomerGatewayAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCustomerGatewayAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the association information for customer gateways that are associated with devices and links in your global network.
    /// </remarks>
    public Task<GetCustomerGatewayAssociationsResponse> GetCustomerGatewayAssociations(GetCustomerGatewayAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("customerGatewayArns", request.CustomerGatewayArns),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomerGatewayAssociationsResponse>(),
            GetCustomerGatewayAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Customer Gateway Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCustomerGatewayAssociationsResponse"/> of <see cref="GetCustomerGatewayAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Gets the association information for customer gateways that are associated with devices and links in your global network.
    /// </remarks>
    public Task<ApiResult<GetCustomerGatewayAssociationsResponse, GetCustomerGatewayAssociationsError>> GetCustomerGatewayAssociationsAsResult(GetCustomerGatewayAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/global-networks/{GlobalNetworkId}/customer-gateway-associations"),
            [new TemplateParam("GlobalNetworkId", request.GlobalNetworkId)],
            [
                new Param("customerGatewayArns", request.CustomerGatewayArns),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomerGatewayAssociationsResponse>(),
            GetCustomerGatewayAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
