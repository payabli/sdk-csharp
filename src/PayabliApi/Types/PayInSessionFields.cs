using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Which payment fields the component shows, for each offered method. Each
/// field is `required` by default. Configure only the methods you offer.
/// Not available for `autopay`.
/// </summary>
[Serializable]
public record PayInSessionFields : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The card fields. Applies to `pay`, `auth`, and `tokenize` when `methods` includes `card`.
    /// </summary>
    [JsonPropertyName("card")]
    public PayInSessionFieldsCard? Card { get; set; }

    /// <summary>
    /// The bank account fields. Applies to `pay` and `tokenize` when `methods` includes `ach`.
    /// </summary>
    [JsonPropertyName("ach")]
    public PayInSessionFieldsAch? Ach { get; set; }

    /// <summary>
    /// The check fields. Applies to `pay` when `methods` includes `check`.
    /// </summary>
    [JsonPropertyName("check")]
    public PayInSessionFieldsCheck? Check { get; set; }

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
