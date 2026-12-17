using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Server-side configuration for a Pay In component: what it does, which
/// payment methods it accepts, and what it already knows about the payment
/// and the customer. The component rejects fields that aren't listed here.
///
/// Which fields apply depends on `operation`:
///
/// - `pay` and `auth` require `paymentDetails` and `customerData`.
/// - `tokenize` requires `tokenization`, and doesn't allow `paymentDetails`,
///   `invoiceData`, `forceCustomerCreation`, or `saveIfSuccess`.
/// - `autopay` requires `paymentDetails`, `customerData`, and `autopay`, and
///   doesn't allow `fields`, `ach`, `defaults.achAccountType`, or
///   `saveIfSuccess`.
/// </summary>
[Serializable]
public record PayInSessionConfig : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action the component performs with the payment method it
    /// collects. Defaults to `pay`.
    ///
    /// - `pay` runs a sale.
    /// - `auth` authorizes a payment without capturing it.
    /// - `tokenize` saves the payment method without running a transaction.
    /// - `autopay` creates a recurring payment (subscription) with a wallet.
    /// </summary>
    [JsonPropertyName("operation")]
    public PayInSessionConfigOperation? Operation { get; set; }

    /// <summary>
    /// A key that keeps the component from submitting the same operation
    /// twice. Use 1 to 64 letters, digits, hyphens, underscores, periods, or
    /// colons. If you leave it out, Payabli generates one for the session.
    /// </summary>
    [JsonPropertyName("idempotencyKey")]
    public string? IdempotencyKey { get; set; }

    /// <summary>
    /// The payment methods the component offers. If you leave this empty,
    /// the component offers every method the paypoint supports for the
    /// operation.
    ///
    /// Each operation supports these methods:
    ///
    /// - `pay`: `card`, `ach`, `check`, `applepay`, `googlepay`
    /// - `auth`: `card`, `applepay`, `googlepay`
    /// - `tokenize`: `card`, `ach`, `applepay`, `googlepay`
    /// - `autopay`: `applepay`, `googlepay`
    /// </summary>
    [JsonPropertyName("methods")]
    public IEnumerable<PayInSessionConfigMethodsItem>? Methods { get; set; }

    [JsonPropertyName("fields")]
    public PayInSessionFields? Fields { get; set; }

    [JsonPropertyName("defaults")]
    public PayInSessionDefaults? Defaults { get; set; }

    [JsonPropertyName("paymentDetails")]
    public PayInSessionPaymentDetails? PaymentDetails { get; set; }

    /// <summary>
    /// The card networks the component accepts. If you leave this empty, the
    /// component accepts every card network the paypoint supports. Apple Pay
    /// and Google Pay use these values to build their payment request.
    /// </summary>
    [JsonPropertyName("acceptedCardBrands")]
    public IEnumerable<PayInSessionConfigAcceptedCardBrandsItem>? AcceptedCardBrands { get; set; }

    [JsonPropertyName("tokenization")]
    public PayInSessionTokenization? Tokenization { get; set; }

    [JsonPropertyName("ach")]
    public PayInSessionAch? Ach { get; set; }

    [JsonPropertyName("autopay")]
    public PayInSessionAutopay? Autopay { get; set; }

    /// <summary>
    /// When `true`, creates a customer record from `customerData` if no
    /// matching customer exists. Defaults to `false`. Applies to `pay`,
    /// `auth`, and `autopay`. For `tokenize`, use
    /// `tokenization.forceCustomerCreation`.
    /// </summary>
    [JsonPropertyName("forceCustomerCreation")]
    public bool? ForceCustomerCreation { get; set; }

    [JsonPropertyName("customerData")]
    public PayInSessionCustomerData? CustomerData { get; set; }

    [JsonPropertyName("invoiceData")]
    public PayInSessionInvoiceData? InvoiceData { get; set; }

    /// <summary>
    /// When `true`, saves the payment method after a successful `pay` or
    /// `auth` operation. Defaults to `false`. Not available for `tokenize`
    /// or `autopay`, or for checks.
    /// </summary>
    [JsonPropertyName("saveIfSuccess")]
    public bool? SaveIfSuccess { get; set; }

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
