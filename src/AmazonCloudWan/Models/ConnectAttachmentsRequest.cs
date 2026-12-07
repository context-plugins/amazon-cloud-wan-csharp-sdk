using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record ConnectAttachmentsRequest
{
    /// <summary>
    /// The ID of a core network where you want to create the attachment.
    /// </summary>
    [JsonPropertyName("CoreNetworkId")]
    public required string CoreNetworkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region where the edge is located.
    /// </summary>
    [JsonPropertyName("EdgeLocation")]
    public required string EdgeLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the attachment between the two connections.
    /// </summary>
    [JsonPropertyName("TransportAttachmentId")]
    public required string TransportAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The routing policy label to apply to the Connect attachment for traffic routing decisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyLabel")]
    public string? RoutingPolicyLabel { get; init; }

    /// <summary>
    /// Specifies whether to enable NAT gateway support on the Connect attachment. NAT is supported only on Connect attachments that use the GRE tunnel protocol. Tunnel-less Connect attachments aren't supported. To enable NAT gateway support, you must also specify at least one NAT rule. If you don't specify a value, NAT gateway support is disabled. Only the core network owner can configure NAT on an attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportConnectAttachmentsRequest? NatGatewaySupport { get; init; }

    /// <summary>
    /// The NAT rules for the Connect attachment, up to 50 rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<NatRuleRequest>? NatGatewayRules { get; init; }

    [JsonPropertyName("Options")]
    public required ConnectAttachmentOptions Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of key-value tags associated with the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The client token associated with the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectAttachmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && TransportAttachmentId.ValueEquals(other.TransportAttachmentId)
            && RoutingPolicyLabel.ValueEquals(other.RoutingPolicyLabel)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && Options.ValueEquals(other.Options)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(EdgeLocation);
        hash.AddValue(TransportAttachmentId);
        hash.AddValue(RoutingPolicyLabel);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(Options);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
