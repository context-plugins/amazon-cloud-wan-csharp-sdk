using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Enum;

namespace AmazonCloudWan.Models.Enums;

/// <summary>
/// The type of change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCoreNetworkChange>))]
public sealed class TypeCoreNetworkChange : OpenStringEnum<TypeCoreNetworkChange>
{
    private TypeCoreNetworkChange(string value) : base(value)
    {
    }

    public static readonly TypeCoreNetworkChange CoreNetworkSegment = new("CORE_NETWORK_SEGMENT");

    public static readonly TypeCoreNetworkChange NetworkFunctionGroup = new("NETWORK_FUNCTION_GROUP");

    public static readonly TypeCoreNetworkChange CoreNetworkEdge = new("CORE_NETWORK_EDGE");

    public static readonly TypeCoreNetworkChange AttachmentMapping = new("ATTACHMENT_MAPPING");

    public static readonly TypeCoreNetworkChange AttachmentRoutePropagation = new("ATTACHMENT_ROUTE_PROPAGATION");

    public static readonly TypeCoreNetworkChange AttachmentRouteStatic = new("ATTACHMENT_ROUTE_STATIC");

    public static readonly TypeCoreNetworkChange RoutingPolicy = new("ROUTING_POLICY");

    public static readonly TypeCoreNetworkChange RoutingPolicySegmentAssociation = new(
        "ROUTING_POLICY_SEGMENT_ASSOCIATION");

    public static readonly TypeCoreNetworkChange RoutingPolicyEdgeAssociation = new("ROUTING_POLICY_EDGE_ASSOCIATION");

    public static readonly TypeCoreNetworkChange RoutingPolicyAttachmentAssociation = new(
        "ROUTING_POLICY_ATTACHMENT_ASSOCIATION");

    public static readonly TypeCoreNetworkChange CoreNetworkConfiguration = new("CORE_NETWORK_CONFIGURATION");

    public static readonly TypeCoreNetworkChange SegmentsConfiguration = new("SEGMENTS_CONFIGURATION");

    public static readonly TypeCoreNetworkChange SegmentActionsConfiguration = new("SEGMENT_ACTIONS_CONFIGURATION");

    public static readonly TypeCoreNetworkChange AttachmentPoliciesConfiguration = new(
        "ATTACHMENT_POLICIES_CONFIGURATION");

    public TResult Match<TResult>(Func<TResult> onCoreNetworkSegment,
        Func<TResult> onNetworkFunctionGroup,
        Func<TResult> onCoreNetworkEdge,
        Func<TResult> onAttachmentMapping,
        Func<TResult> onAttachmentRoutePropagation,
        Func<TResult> onAttachmentRouteStatic,
        Func<TResult> onRoutingPolicy,
        Func<TResult> onRoutingPolicySegmentAssociation,
        Func<TResult> onRoutingPolicyEdgeAssociation,
        Func<TResult> onRoutingPolicyAttachmentAssociation,
        Func<TResult> onCoreNetworkConfiguration,
        Func<TResult> onSegmentsConfiguration,
        Func<TResult> onSegmentActionsConfiguration,
        Func<TResult> onAttachmentPoliciesConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CoreNetworkSegment => onCoreNetworkSegment(),
            _ when this == NetworkFunctionGroup => onNetworkFunctionGroup(),
            _ when this == CoreNetworkEdge => onCoreNetworkEdge(),
            _ when this == AttachmentMapping => onAttachmentMapping(),
            _ when this == AttachmentRoutePropagation => onAttachmentRoutePropagation(),
            _ when this == AttachmentRouteStatic => onAttachmentRouteStatic(),
            _ when this == RoutingPolicy => onRoutingPolicy(),
            _ when this == RoutingPolicySegmentAssociation => onRoutingPolicySegmentAssociation(),
            _ when this == RoutingPolicyEdgeAssociation => onRoutingPolicyEdgeAssociation(),
            _ when this == RoutingPolicyAttachmentAssociation => onRoutingPolicyAttachmentAssociation(),
            _ when this == CoreNetworkConfiguration => onCoreNetworkConfiguration(),
            _ when this == SegmentsConfiguration => onSegmentsConfiguration(),
            _ when this == SegmentActionsConfiguration => onSegmentActionsConfiguration(),
            _ when this == AttachmentPoliciesConfiguration => onAttachmentPoliciesConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onCoreNetworkSegment,
        Action onNetworkFunctionGroup,
        Action onCoreNetworkEdge,
        Action onAttachmentMapping,
        Action onAttachmentRoutePropagation,
        Action onAttachmentRouteStatic,
        Action onRoutingPolicy,
        Action onRoutingPolicySegmentAssociation,
        Action onRoutingPolicyEdgeAssociation,
        Action onRoutingPolicyAttachmentAssociation,
        Action onCoreNetworkConfiguration,
        Action onSegmentsConfiguration,
        Action onSegmentActionsConfiguration,
        Action onAttachmentPoliciesConfiguration,
        Action<string> otherwise)
    {
        if (this == CoreNetworkSegment) onCoreNetworkSegment();
        else if (this == NetworkFunctionGroup) onNetworkFunctionGroup();
        else if (this == CoreNetworkEdge) onCoreNetworkEdge();
        else if (this == AttachmentMapping) onAttachmentMapping();
        else if (this == AttachmentRoutePropagation) onAttachmentRoutePropagation();
        else if (this == AttachmentRouteStatic) onAttachmentRouteStatic();
        else if (this == RoutingPolicy) onRoutingPolicy();
        else if (this == RoutingPolicySegmentAssociation) onRoutingPolicySegmentAssociation();
        else if (this == RoutingPolicyEdgeAssociation) onRoutingPolicyEdgeAssociation();
        else if (this == RoutingPolicyAttachmentAssociation) onRoutingPolicyAttachmentAssociation();
        else if (this == CoreNetworkConfiguration) onCoreNetworkConfiguration();
        else if (this == SegmentsConfiguration) onSegmentsConfiguration();
        else if (this == SegmentActionsConfiguration) onSegmentActionsConfiguration();
        else if (this == AttachmentPoliciesConfiguration) onAttachmentPoliciesConfiguration();
        else otherwise(Value);
    }
}
