using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record VpcAttachmentsRequest
{
    /// <summary>
    /// The ID of a core network for the VPC attachment.
    /// </summary>
    [JsonPropertyName("CoreNetworkId")]
    public required string CoreNetworkId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the VPC.
    /// </summary>
    [JsonPropertyName("VpcArn")]
    public required string VpcArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnet ARN of the VPC attachment.
    /// </summary>
    [JsonPropertyName("SubnetArns")]
    public required IReadOnlyList<string> SubnetArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public VpcOptions? Options { get; init; }

    /// <summary>
    /// The routing policy label to apply to the VPC attachment for traffic routing decisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyLabel")]
    public string? RoutingPolicyLabel { get; init; }

    /// <summary>
    /// Specifies whether to enable NAT gateway support on the VPC attachment. To enable NAT gateway support, you must also specify at least one NAT rule. If you don't specify a value, NAT gateway support is disabled. Only the core network owner can configure NAT on an attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportVpcAttachmentsRequest? NatGatewaySupport { get; init; }

    /// <summary>
    /// The NAT rules for the VPC attachment, up to 50 rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<NatRuleRequest>? NatGatewayRules { get; init; }

    /// <summary>
    /// The key-value tags associated with the request.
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

    public virtual bool Equals(VpcAttachmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && VpcArn.ValueEquals(other.VpcArn)
            && SubnetArns.ValueEquals(other.SubnetArns)
            && Options.ValueEquals(other.Options)
            && RoutingPolicyLabel.ValueEquals(other.RoutingPolicyLabel)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(VpcArn);
        hash.AddValue(SubnetArns);
        hash.AddValue(Options);
        hash.AddValue(RoutingPolicyLabel);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
