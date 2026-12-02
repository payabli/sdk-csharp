using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A paypoint you can order devices for.
/// </summary>
[Serializable]
public record DeviceOrderRecipientPaypoint : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The paypoint ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// The paypoint's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The paypoint's entry name. Send it as `entryName` in the order request. `null` when the paypoint has no entry name.
    /// </summary>
    [JsonPropertyName("entryName")]
    public string? EntryName { get; set; }

    /// <summary>
    /// The ID of the paypoint's parent organization.
    /// </summary>
    [JsonPropertyName("organizationId")]
    public required long OrganizationId { get; set; }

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
