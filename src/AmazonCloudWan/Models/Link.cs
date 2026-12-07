using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;
using AmazonCloudWan.Models.Enums;

namespace AmazonCloudWan.Models;

public record Link
{
    /// <summary>
    /// The ID of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkId")]
    public string? LinkId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkArn")]
    public string? LinkArn { get; init; }

    /// <summary>
    /// The ID of the global network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNetworkId")]
    public string? GlobalNetworkId { get; init; }

    /// <summary>
    /// The ID of the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public string? SiteId { get; init; }

    /// <summary>
    /// The description of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bandwidth")]
    public Bandwidth? Bandwidth { get; init; }

    /// <summary>
    /// The provider of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// The date and time that the link was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The state of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAwsNetworkManagerLinksApi? State { get; init; }

    /// <summary>
    /// The tags for the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Link? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LinkId.ValueEquals(other.LinkId)
            && LinkArn.ValueEquals(other.LinkArn)
            && GlobalNetworkId.ValueEquals(other.GlobalNetworkId)
            && SiteId.ValueEquals(other.SiteId)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Bandwidth.ValueEquals(other.Bandwidth)
            && Provider.ValueEquals(other.Provider)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LinkId);
        hash.AddValue(LinkArn);
        hash.AddValue(GlobalNetworkId);
        hash.AddValue(SiteId);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Bandwidth);
        hash.AddValue(Provider);
        hash.AddValue(CreatedAt);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
