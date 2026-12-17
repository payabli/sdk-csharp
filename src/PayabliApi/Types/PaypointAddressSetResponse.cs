using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A location's own addresses and the address Payabli uses for the location.
/// </summary>
[Serializable]
public record PaypointAddressSetResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The location's own addresses, from 0 to 5.
    /// </summary>
    [JsonPropertyName("addresses")]
    public IEnumerable<PaypointAddressResponse> Addresses { get; set; } =
        new List<PaypointAddressResponse>();

    /// <summary>
    /// The address Payabli uses for the location: the location's own
    /// complete `physical` address, or else the business's complete legal
    /// address. Payabli uses it as the paypoint's address elsewhere in the
    /// API, on printed checks, and for payouts. `null` when neither address
    /// is complete.
    /// </summary>
    [JsonPropertyName("locationAddress")]
    public BusinessAddressResponse? LocationAddress { get; set; }

    /// <summary>
    /// Where `locationAddress` comes from: `paypoint` for the location's own
    /// `physical` address, or `business` for the business's legal address.
    /// `null` when there's no location address.
    /// </summary>
    [JsonPropertyName("locationSource")]
    public PaypointAddressSetResponseLocationSource? LocationSource { get; set; }

    /// <summary>
    /// Hypermedia links for the location's addresses.
    /// </summary>
    [JsonPropertyName("_links")]
    public required PaypointAddressLinks Links { get; set; }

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
