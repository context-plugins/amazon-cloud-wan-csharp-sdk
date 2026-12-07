using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record NatRuleRequest
{
    /// <summary>
    /// The rule number, from 1 to 32766. Each rule number must be unique for the attachment.
    /// </summary>
    [JsonPropertyName("RuleNumber")]
    public required int RuleNumber { get; init; }

    /// <summary>
    /// The IPv4 CIDR block to match against the source address of traffic from the attachment. The CIDR block can't overlap with the multicast range (224.0.0.0/4).
    /// </summary>
    [JsonPropertyName("MatchSourceCidr")]
    public required string MatchSourceCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IPv4 CIDR block to translate matching source addresses to. The prefix length must be the same as the prefix length of MatchSourceCidr. The CIDR block must be within a private (RFC 1918) or shared address space (RFC 6598) range. The CIDR blocks of the NAT rules of an attachment can't overlap with each other.
    /// </summary>
    [JsonPropertyName("NatCidr")]
    public required string NatCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
