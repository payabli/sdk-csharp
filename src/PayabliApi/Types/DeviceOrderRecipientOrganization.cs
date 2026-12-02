using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// An organization you can order devices for.
/// </summary>
[Serializable]
public record DeviceOrderRecipientOrganization : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The organization ID. Send it as `organizationId` in the order request.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// The organization's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The organization's entry name. `null` when the organization has no entry name.
    /// </summary>
    [JsonPropertyName("entryName")]
    public string? EntryName { get; set; }

    /// <summary>
    /// The ID of the organization's parent organization.
    /// </summary>
    [JsonPropertyName("parentId")]
    public required long ParentId { get; set; }

    /// <summary>
    /// Whether device ordering is enabled for the organization.
    /// </summary>
    [JsonPropertyName("deviceOrderingEnabled")]
    public required bool DeviceOrderingEnabled { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
