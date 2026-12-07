using System;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record OrganizationsServiceAccessRequest
{
    /// <summary>
    /// The action to take for the update request. This can be either ENABLE or DISABLE.
    /// </summary>
    [JsonPropertyName("Action")]
    public required string Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
