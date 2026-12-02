using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The organizations and paypoints you can order devices for.
/// </summary>
[Serializable]
public record DeviceOrderRecipients : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The organizations you can order devices for.
    /// </summary>
    [JsonPropertyName("organizations")]
    public IEnumerable<DeviceOrderRecipientOrganization> Organizations { get; set; } =
        new List<DeviceOrderRecipientOrganization>();

    /// <summary>
    /// The paypoints you can order devices for.
    /// </summary>
    [JsonPropertyName("paypoints")]
    public IEnumerable<DeviceOrderRecipientPaypoint> Paypoints { get; set; } =
        new List<DeviceOrderRecipientPaypoint>();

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
