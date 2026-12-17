using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The recurring payment schedule. Required for `autopay`, and not allowed
/// for other operations.
/// </summary>
[Serializable]
public record PayInSessionAutopay : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// How often the recurring payment runs.
    /// </summary>
    [JsonPropertyName("frequency")]
    public required PayInSessionAutopayFrequency Frequency { get; set; }

    /// <summary>
    /// The date of the first payment, in `YYYY-MM-DD` format. Must be tomorrow or later, in UTC.
    /// </summary>
    [JsonPropertyName("startDate")]
    public required DateOnly StartDate { get; set; }

    /// <summary>
    /// The date of the last payment, in `YYYY-MM-DD` format. Must be after
    /// `startDate`. Required unless `untilCancel` is `true`, and not allowed
    /// when it is.
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// When `true`, the recurring payment runs until it's canceled. Defaults to `false`.
    /// </summary>
    [JsonPropertyName("untilCancel")]
    public bool? UntilCancel { get; set; }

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
