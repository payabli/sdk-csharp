using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A business's legal address and the locations that have their own addresses.
/// </summary>
[Serializable]
public record BusinessAddressesResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The business's legal address. `null` when the business doesn't have one.
    /// </summary>
    [JsonPropertyName("legalAddress")]
    public BusinessAddressResponse? LegalAddress { get; set; }

    /// <summary>
    /// The business's locations that have their own addresses, oldest first.
    /// A location without its own addresses isn't listed.
    /// </summary>
    [JsonPropertyName("locations")]
    public IEnumerable<BusinessLocationAddresses> Locations { get; set; } =
        new List<BusinessLocationAddresses>();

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
