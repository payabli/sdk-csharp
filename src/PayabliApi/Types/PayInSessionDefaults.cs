using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Default values the component pre-selects.
/// </summary>
[Serializable]
public record PayInSessionDefaults : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The bank account type the component pre-selects. It must be one of
    /// `ach.allowedAccountTypes`. If you leave it out, the component selects
    /// the first allowed account type. Not available for `auth` or
    /// `autopay`.
    /// </summary>
    [JsonPropertyName("achAccountType")]
    public PayInSessionDefaultsAchAccountType? AchAccountType { get; set; }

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
