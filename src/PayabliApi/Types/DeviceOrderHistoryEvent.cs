using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One event in the order's history.
/// </summary>
[Serializable]
public record DeviceOrderHistoryEvent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// When the event happened, in UTC.
    /// </summary>
    [JsonPropertyName("at")]
    public required DateTime At { get; set; }

    /// <summary>
    /// The event name, for example `DeviceOrderPlaced` or `DeviceOrderCanceled`.
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; set; }

    /// <summary>
    /// The status before the event. `null` for the event that placed the order.
    /// </summary>
    [JsonPropertyName("fromStatus")]
    public DeviceOrderStatus? FromStatus { get; set; }

    /// <summary>
    /// The status after the event.
    /// </summary>
    [JsonPropertyName("toStatus")]
    public required DeviceOrderStatus ToStatus { get; set; }

    /// <summary>
    /// Who caused the event.
    /// </summary>
    [JsonPropertyName("actingUser")]
    public required string ActingUser { get; set; }

    /// <summary>
    /// A note about the event.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }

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
