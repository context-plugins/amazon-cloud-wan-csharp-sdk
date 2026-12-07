using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudWan.Core.Extensions;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Models;

public record GlobalNetworksDevicesRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AWSLocation")]
    public AwsLocation? AwsLocation { get; init; }

    /// <summary>
    /// A description of the device. Constraints: Maximum length of 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The vendor of the device. Constraints: Maximum length of 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vendor")]
    public string? Vendor { get; init; }

    /// <summary>
    /// The model of the device. Constraints: Maximum length of 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Model")]
    public string? Model { get; init; }

    /// <summary>
    /// The serial number of the device. Constraints: Maximum length of 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SerialNumber")]
    public string? SerialNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public Location? Location { get; init; }

    /// <summary>
    /// The ID of the site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public string? SiteId { get; init; }

    /// <summary>
    /// The tags to apply to the resource during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalNetworksDevicesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsLocation.ValueEquals(other.AwsLocation)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && Vendor.ValueEquals(other.Vendor)
            && Model.ValueEquals(other.Model)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && Location.ValueEquals(other.Location)
            && SiteId.ValueEquals(other.SiteId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsLocation);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(Vendor);
        hash.AddValue(Model);
        hash.AddValue(SerialNumber);
        hash.AddValue(Location);
        hash.AddValue(SiteId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
