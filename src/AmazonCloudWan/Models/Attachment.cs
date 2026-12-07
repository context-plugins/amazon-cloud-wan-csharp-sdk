using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record Attachment
{
    /// <summary>
    /// The ID of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ARN of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkArn")]
    public string? CoreNetworkArn { get; init; }

    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The ID of the attachment account owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// The type of attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentType")]
    public AttachmentType? AttachmentType { get; init; }

    /// <summary>
    /// The state of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerDirectConnectGatewayAttachmentsApi? State { get; init; }

    /// <summary>
    /// The Region where the edge is located. This is returned for all attachment types except a Direct Connect gateway attachment, which instead returns EdgeLocations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The edge locations that the Direct Connect gateway is associated with. This is returned only for Direct Connect gateway attachments. All other attachment types retrun EdgeLocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocations")]
    public IReadOnlyList<string>? EdgeLocations { get; init; }

    /// <summary>
    /// The attachment resource ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The policy rule number associated with the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentPolicyRuleNumber")]
    public int? AttachmentPolicyRuleNumber { get; init; }

    /// <summary>
    /// The name of the segment attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    /// <summary>
    /// The name of the network function group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFunctionGroupName")]
    public string? NetworkFunctionGroupName { get; init; }

    /// <summary>
    /// The state of NAT gateway support on the attachment. This is returned only to the core network owner for attachment types that support NAT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupport? NatGatewaySupport { get; init; }

    /// <summary>
    /// Indicates whether the core network installs system routes for the NAT CIDR blocks of the attachment's NAT rules. This is returned only to the core network owner for attachment types that support NAT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatSystemRouteSupport")]
    public bool? NatSystemRouteSupport { get; init; }

    /// <summary>
    /// The tags associated with the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProposedSegmentChange")]
    public ProposedSegmentChange? ProposedSegmentChange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProposedNetworkFunctionGroupChange")]
    public ProposedNetworkFunctionGroupChange? ProposedNetworkFunctionGroupChange { get; init; }

    /// <summary>
    /// The timestamp when the attachment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the attachment was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Describes the error associated with the attachment request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModificationErrors")]
    public IReadOnlyList<AttachmentError>? LastModificationErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Attachment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && CoreNetworkArn.ValueEquals(other.CoreNetworkArn)
            && AttachmentId.ValueEquals(other.AttachmentId)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && AttachmentType.ValueEquals(other.AttachmentType)
            && State.ValueEquals(other.State)
            && EdgeLocation.ValueEquals(other.EdgeLocation)
            && EdgeLocations.ValueEquals(other.EdgeLocations)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && AttachmentPolicyRuleNumber.ValueEquals(other.AttachmentPolicyRuleNumber)
            && SegmentName.ValueEquals(other.SegmentName)
            && NetworkFunctionGroupName.ValueEquals(other.NetworkFunctionGroupName)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatSystemRouteSupport.ValueEquals(other.NatSystemRouteSupport)
            && Tags.ValueEquals(other.Tags)
            && ProposedSegmentChange.ValueEquals(other.ProposedSegmentChange)
            && ProposedNetworkFunctionGroupChange.ValueEquals(other.ProposedNetworkFunctionGroupChange)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LastModificationErrors.ValueEquals(other.LastModificationErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(CoreNetworkArn);
        hash.AddValue(AttachmentId);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(AttachmentType);
        hash.AddValue(State);
        hash.AddValue(EdgeLocation);
        hash.AddValue(EdgeLocations);
        hash.AddValue(ResourceArn);
        hash.AddValue(AttachmentPolicyRuleNumber);
        hash.AddValue(SegmentName);
        hash.AddValue(NetworkFunctionGroupName);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatSystemRouteSupport);
        hash.AddValue(Tags);
        hash.AddValue(ProposedSegmentChange);
        hash.AddValue(ProposedNetworkFunctionGroupChange);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(LastModificationErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
