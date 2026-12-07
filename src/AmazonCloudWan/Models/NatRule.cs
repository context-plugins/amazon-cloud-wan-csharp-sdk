using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record NatRule
{
    /// <summary>
    /// The rule number. Rule numbers identify the rules of an attachment and don't set the order in which rules are evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    /// <summary>
    /// The source CIDR block that the rule matches for traffic from the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchSourceCidr")]
    public string? MatchSourceCidr { get; init; }

    /// <summary>
    /// The CIDR block that matching source addresses are translated to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatCidr")]
    public string? NatCidr { get; init; }

    /// <summary>
    /// The state of the NAT rule. The possible values are the following: CREATING: The rule is being created. MODIFYING: The rule is being modified. DELETING: The rule is being deleted. ACTIVATING: NAT gateway support is being enabled, and the rule is being applied. ACTIVATED: NAT gateway support is enabled, and the rule is applied. DEACTIVATING: NAT gateway support is being disabled, and the rule is being removed from use. DEACTIVATED: NAT gateway support is disabled, and the rule isn't applied. FAILED: The attachment failed to be created, and the rule isn't applied. PENDING_ATTACHMENT_ACCEPTANCE: T
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateNatRule? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
