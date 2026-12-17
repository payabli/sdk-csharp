using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The card fields. Applies to `pay`, `auth`, and `tokenize` when `methods` includes `card`.
/// </summary>
[Serializable]
public record PayInSessionFieldsCard : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("holderName")]
    public PayInSessionFieldRequirement? HolderName { get; set; }

    [JsonPropertyName("cvv")]
    public PayInSessionFieldRequirement? Cvv { get; set; }

    [JsonPropertyName("postalCode")]
    public PayInSessionFieldRequirement? PostalCode { get; set; }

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
