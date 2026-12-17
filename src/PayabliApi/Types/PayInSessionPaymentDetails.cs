using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The payment amount and details. Required for `pay`, `auth`, and
/// `autopay`. Not allowed for `tokenize`.
/// </summary>
[Serializable]
public record PayInSessionPaymentDetails : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The total amount to charge, including any `serviceFee`. Must be greater than 0.
    /// </summary>
    [JsonPropertyName("totalAmount")]
    public required double TotalAmount { get; set; }

    /// <summary>
    /// A service fee already included in `totalAmount`. Must be 0 or more, and less than `totalAmount`.
    /// </summary>
    [JsonPropertyName("serviceFee")]
    public double? ServiceFee { get; set; }

    /// <summary>
    /// The currency code. If you leave it out, the component displays USD.
    /// </summary>
    [JsonPropertyName("currency")]
    public PayInSessionPaymentDetailsCurrency? Currency { get; set; }

    /// <summary>
    /// The check number. When the customer pays by check, the number captured from the check replaces this value.
    /// </summary>
    [JsonPropertyName("checkNumber")]
    public string? CheckNumber { get; set; }

    /// <summary>
    /// A unique identifier for the check. When the customer pays by check, the value captured from the check replaces this value.
    /// </summary>
    [JsonPropertyName("checkUniqueId")]
    public string? CheckUniqueId { get; set; }

    /// <summary>
    /// A description of the order.
    /// </summary>
    [JsonPropertyName("orderDescription")]
    public string? OrderDescription { get; set; }

    /// <summary>
    /// Your identifier for the order.
    /// </summary>
    [JsonPropertyName("orderId")]
    public string? OrderId { get; set; }

    /// <summary>
    /// An alternative identifier for the order.
    /// </summary>
    [JsonPropertyName("orderIdAlternative")]
    public string? OrderIdAlternative { get; set; }

    /// <summary>
    /// A description of the payment.
    /// </summary>
    [JsonPropertyName("paymentDescription")]
    public string? PaymentDescription { get; set; }

    /// <summary>
    /// The descriptor that appears on the customer's statement.
    /// </summary>
    [JsonPropertyName("settlementDescriptor")]
    public string? SettlementDescriptor { get; set; }

    /// <summary>
    /// A group number to associate with the transaction.
    /// </summary>
    [JsonPropertyName("groupNumber")]
    public string? GroupNumber { get; set; }

    /// <summary>
    /// Whether the transaction is unbundled.
    /// </summary>
    [JsonPropertyName("unbundled")]
    public bool? Unbundled { get; set; }

    /// <summary>
    /// Line-item categories for the payment. Up to 50.
    /// </summary>
    [JsonPropertyName("categories")]
    public IEnumerable<PayInSessionPaymentCategory>? Categories { get; set; }

    /// <summary>
    /// How to split the payment's funds between accounts. Up to 50 allocations.
    /// </summary>
    [JsonPropertyName("splitFunding")]
    public IEnumerable<PayInSessionSplitFunding>? SplitFunding { get; set; }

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
