using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record OrganizationStatus
{
    /// <summary>
    /// The ID of an Amazon Web Services Organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationId")]
    public string? OrganizationId { get; init; }

    /// <summary>
    /// The status of the organization's AWS service access. This will be ENABLED or DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationAwsServiceAccessStatus")]
    public string? OrganizationAwsServiceAccessStatus { get; init; }

    /// <summary>
    /// The status of the SLR deployment for the account. This will be either SUCCEEDED or IN_PROGRESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SLRDeploymentStatus")]
    public string? SlrDeploymentStatus { get; init; }

    /// <summary>
    /// The current service-linked role (SLR) deployment status for an Amazon Web Services Organization's accounts. This will be either SUCCEEDED or IN_PROGRESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountStatusList")]
    public IReadOnlyList<AccountStatus>? AccountStatusList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationId.ValueEquals(other.OrganizationId)
            && OrganizationAwsServiceAccessStatus.ValueEquals(other.OrganizationAwsServiceAccessStatus)
            && SlrDeploymentStatus.ValueEquals(other.SlrDeploymentStatus)
            && AccountStatusList.ValueEquals(other.AccountStatusList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationId);
        hash.AddValue(OrganizationAwsServiceAccessStatus);
        hash.AddValue(SlrDeploymentStatus);
        hash.AddValue(AccountStatusList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
