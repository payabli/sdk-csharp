using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The order's payment details.
/// </summary>
[Serializable]
public record DeviceOrderPayment : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("paymentOption")]
    public required DeviceOrderPaymentOption PaymentOption { get; set; }

    [JsonPropertyName("paymentStatus")]
    public required DeviceOrderPaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// The ID of the invoice Payabli created for the order.
    /// </summary>
    [JsonPropertyName("invoiceId")]
    public required long InvoiceId { get; set; }

    /// <summary>
    /// The number of the invoice Payabli created for the order.
    /// </summary>
    [JsonPropertyName("invoiceNumber")]
    public required string InvoiceNumber { get; set; }

    /// <summary>
    /// When the order was paid, in UTC. `null` until it's paid.
    /// </summary>
    [JsonPropertyName("paidAt")]
    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// The payment method used. `null` until the order is paid.
    /// </summary>
    [JsonPropertyName("method")]
    public string? Method { get; set; }

    /// <summary>
    /// The last four digits of the card used. `null` until the order is paid.
    /// </summary>
    [JsonPropertyName("lastFour")]
    public string? LastFour { get; set; }

    /// <summary>
    /// The ID of the payment transaction. `null` until the order is paid.
    /// </summary>
    [JsonPropertyName("transactionId")]
    public string? TransactionId { get; set; }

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
