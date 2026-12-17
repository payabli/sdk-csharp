using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One embedded component to initialize and its configuration.
/// </summary>
[Serializable]
public record SessionComponent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A name for this component within the session. It defaults to
    /// `type`, and it's required when the session has more than one
    /// component. Keys must be unique within the session. Use 1 to 64
    /// characters: a lowercase letter, then lowercase letters, digits,
    /// hyphens, or underscores.
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    /// The component type to render.
    /// </summary>
    [JsonPropertyName("type")]
    public required SessionComponentType Type { get; set; }

    /// <summary>
    /// The component's configuration. The shape depends on the `type` field in the same object.
    /// </summary>
    [JsonPropertyName("config")]
    public required PayInSessionConfig Config { get; set; }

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
