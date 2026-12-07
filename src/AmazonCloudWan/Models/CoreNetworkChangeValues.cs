using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record CoreNetworkChangeValues
{
    /// <summary>
    /// The names of the segments in a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentName")]
    public string? SegmentName { get; init; }

    /// <summary>
    /// The network function group name if the change event is associated with a network function group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkFunctionGroupName")]
    public string? NetworkFunctionGroupName { get; init; }

    /// <summary>
    /// The Regions where edges are located in a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EdgeLocations")]
    public IReadOnlyList<string>? EdgeLocations { get; init; }

    /// <summary>
    /// The ASN of a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Asn")]
    public int? Asn { get; init; }

    /// <summary>
    /// The IP addresses used for a core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The ID of the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIdentifier")]
    public string? DestinationIdentifier { get; init; }

    /// <summary>
    /// The inside IP addresses used for core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsideCidrBlocks")]
    public IReadOnlyList<string>? InsideCidrBlocks { get; init; }

    /// <summary>
    /// The shared segments for a core network change value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedSegments")]
    public IReadOnlyList<string>? SharedSegments { get; init; }

    /// <summary>
    /// Describes the service insertion action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceInsertionActions")]
    public IReadOnlyList<ServiceInsertionAction>? ServiceInsertionActions { get; init; }

    /// <summary>
    /// Indicates whether Equal Cost Multipath (ECMP) is enabled for the core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnEcmpSupport")]
    public bool? VpnEcmpSupport { get; init; }

    /// <summary>
    /// Indicates whether public DNS support is supported. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsSupport")]
    public bool? DnsSupport { get; init; }

    /// <summary>
    /// Indicates whether security group referencing is enabled for the core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupReferencingSupport")]
    public bool? SecurityGroupReferencingSupport { get; init; }

    /// <summary>
    /// The routing policy direction (inbound/outbound) in the core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyDirection")]
    public RoutingPolicyDirection? RoutingPolicyDirection { get; init; }

    /// <summary>
    /// The routing policy configuration in the core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicy")]
    public string? RoutingPolicy { get; init; }

    /// <summary>
    /// The edge locations of peers in the core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerEdgeLocations")]
    public IReadOnlyList<string>? PeerEdgeLocations { get; init; }

    /// <summary>
    /// The attachment identifier in the core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The names of the routing policies and other association details in the core network change values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingPolicyAssociationDetails")]
    public IReadOnlyList<RoutingPolicyAssociationDetail>? RoutingPolicyAssociationDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreNetworkChangeValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SegmentName.ValueEquals(other.SegmentName)
            && NetworkFunctionGroupName.ValueEquals(other.NetworkFunctionGroupName)
            && EdgeLocations.ValueEquals(other.EdgeLocations)
            && Asn.ValueEquals(other.Asn)
            && Cidr.ValueEquals(other.Cidr)
            && DestinationIdentifier.ValueEquals(other.DestinationIdentifier)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && SharedSegments.ValueEquals(other.SharedSegments)
            && ServiceInsertionActions.ValueEquals(other.ServiceInsertionActions)
            && VpnEcmpSupport.ValueEquals(other.VpnEcmpSupport)
            && DnsSupport.ValueEquals(other.DnsSupport)
            && SecurityGroupReferencingSupport.ValueEquals(other.SecurityGroupReferencingSupport)
            && RoutingPolicyDirection.ValueEquals(other.RoutingPolicyDirection)
            && RoutingPolicy.ValueEquals(other.RoutingPolicy)
            && PeerEdgeLocations.ValueEquals(other.PeerEdgeLocations)
            && AttachmentId.ValueEquals(other.AttachmentId)
            && RoutingPolicyAssociationDetails.ValueEquals(other.RoutingPolicyAssociationDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SegmentName);
        hash.AddValue(NetworkFunctionGroupName);
        hash.AddValue(EdgeLocations);
        hash.AddValue(Asn);
        hash.AddValue(Cidr);
        hash.AddValue(DestinationIdentifier);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(SharedSegments);
        hash.AddValue(ServiceInsertionActions);
        hash.AddValue(VpnEcmpSupport);
        hash.AddValue(DnsSupport);
        hash.AddValue(SecurityGroupReferencingSupport);
        hash.AddValue(RoutingPolicyDirection);
        hash.AddValue(RoutingPolicy);
        hash.AddValue(PeerEdgeLocations);
        hash.AddValue(AttachmentId);
        hash.AddValue(RoutingPolicyAssociationDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
