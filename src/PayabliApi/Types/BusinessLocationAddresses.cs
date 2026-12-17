using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A location (paypoint) of the business and its own addresses.
/// </summary>
[Serializable]
public record BusinessLocationAddresses : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The paypoint reference.
    /// </summary>
    [JsonPropertyName("paypointReference")]
    public required string PaypointReference { get; set; }

    /// <summary>
    /// The name the location does business as (DBA).
    /// </summary>
    [JsonPropertyName("dbaName")]
    public string? DbaName { get; set; }

    /// <summary>
    /// The location's own addresses.
    /// </summary>
    [JsonPropertyName("addresses")]
    public IEnumerable<PaypointAddressResponse> Addresses { get; set; } =
        new List<PaypointAddressResponse>();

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
