using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record CoreNetworkChangeEventValues
{
    /// <summary>
    /// The edge location for the core network change event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocation")]
    public string? EdgeLocation { get; init; }

    /// <summary>
    /// The edge location of the peer in a core network change event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerEdgeLocation")]
    public string? PeerEdgeLocation { get; init; }

    /// <summary>
    /// The routing policy direction (inbound/outbound) in a core network change event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyDirection")]
    public RoutingPolicyDirectionCoreNetworkChangeEventValues? RoutingPolicyDirection { get; init; }

    /// <summary>
    /// The segment name if the change event is associated with a segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    /// <summary>
    /// The changed network function group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFunctionGroupName")]
    public string? NetworkFunctionGroupName { get; init; }

    /// <summary>
    /// The ID of the attachment if the change event is associated with an attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// For a STATIC_ROUTE event, this is the IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The names of the routing policies and other association details in a core network change event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyAssociationDetails")]
    public IReadOnlyList<RoutingPolicyAssociationDetail>? RoutingPolicyAssociationDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworkChangeEventValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EdgeLocation.ValueEquals(other.EdgeLocation)
            && PeerEdgeLocation.ValueEquals(other.PeerEdgeLocation)
            && RoutingPolicyDirection.ValueEquals(other.RoutingPolicyDirection)
            && SegmentName.ValueEquals(other.SegmentName)
            && NetworkFunctionGroupName.ValueEquals(other.NetworkFunctionGroupName)
            && AttachmentId.ValueEquals(other.AttachmentId)
            && Cidr.ValueEquals(other.Cidr)
            && RoutingPolicyAssociationDetails.ValueEquals(other.RoutingPolicyAssociationDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EdgeLocation);
        hash.AddValue(PeerEdgeLocation);
        hash.AddValue(RoutingPolicyDirection);
        hash.AddValue(SegmentName);
        hash.AddValue(NetworkFunctionGroupName);
        hash.AddValue(AttachmentId);
        hash.AddValue(Cidr);
        hash.AddValue(RoutingPolicyAssociationDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
