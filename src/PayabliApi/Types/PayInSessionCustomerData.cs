using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The customer the payment is for. The component doesn't accept customer
/// details from the browser, so pass them here. Required for `pay`, `auth`,
/// `autopay`, and `tokenize` with `customerMode` set to `customer`. Not
/// allowed for `tokenize` with `customerMode` set to `anonymous`. Every
/// field is optional, and an empty object is allowed when you create the
/// session. Include the fields that your paypoint uses to identify
/// customers, such as `customerNumber`. If one is missing, the payment
/// fails when the customer submits it.
/// </summary>
[Serializable]
public record PayInSessionCustomerData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The Payabli identifier of an existing customer.
    /// </summary>
    [JsonPropertyName("customerId")]
    public long? CustomerId { get; set; }

    /// <summary>
    /// The customer's status.
    /// </summary>
    [JsonPropertyName("customerStatus")]
    public int? CustomerStatus { get; set; }

    /// <summary>
    /// The customer's first name.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    /// <summary>
    /// The customer's last name.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    /// <summary>
    /// The customer's company name.
    /// </summary>
    [JsonPropertyName("company")]
    public string? Company { get; set; }

    /// <summary>
    /// Your identifier for the customer.
    /// </summary>
    [JsonPropertyName("customerNumber")]
    public string? CustomerNumber { get; set; }

    /// <summary>
    /// The first line of the customer's billing address.
    /// </summary>
    [JsonPropertyName("billingAddress1")]
    public string? BillingAddress1 { get; set; }

    /// <summary>
    /// The second line of the customer's billing address.
    /// </summary>
    [JsonPropertyName("billingAddress2")]
    public string? BillingAddress2 { get; set; }

    /// <summary>
    /// The customer's billing city.
    /// </summary>
    [JsonPropertyName("billingCity")]
    public string? BillingCity { get; set; }

    /// <summary>
    /// The customer's billing state or province.
    /// </summary>
    [JsonPropertyName("billingState")]
    public string? BillingState { get; set; }

    /// <summary>
    /// The customer's billing ZIP or postal code.
    /// </summary>
    [JsonPropertyName("billingZip")]
    public string? BillingZip { get; set; }

    /// <summary>
    /// The customer's billing country.
    /// </summary>
    [JsonPropertyName("billingCountry")]
    public string? BillingCountry { get; set; }

    /// <summary>
    /// The customer's phone number.
    /// </summary>
    [JsonPropertyName("billingPhone")]
    public string? BillingPhone { get; set; }

    /// <summary>
    /// The customer's email address.
    /// </summary>
    [JsonPropertyName("billingEmail")]
    public string? BillingEmail { get; set; }

    /// <summary>
    /// The first line of the customer's shipping address.
    /// </summary>
    [JsonPropertyName("shippingAddress1")]
    public string? ShippingAddress1 { get; set; }

    /// <summary>
    /// The second line of the customer's shipping address.
    /// </summary>
    [JsonPropertyName("shippingAddress2")]
    public string? ShippingAddress2 { get; set; }

    /// <summary>
    /// The customer's shipping city.
    /// </summary>
    [JsonPropertyName("shippingCity")]
    public string? ShippingCity { get; set; }

    /// <summary>
    /// The customer's shipping state or province.
    /// </summary>
    [JsonPropertyName("shippingState")]
    public string? ShippingState { get; set; }

    /// <summary>
    /// The customer's shipping ZIP or postal code.
    /// </summary>
    [JsonPropertyName("shippingZip")]
    public string? ShippingZip { get; set; }

    /// <summary>
    /// The customer's shipping country.
    /// </summary>
    [JsonPropertyName("shippingCountry")]
    public string? ShippingCountry { get; set; }

    /// <summary>
    /// Custom key-value data to store with the customer. Up to 100 entries.
    /// </summary>
    [JsonPropertyName("additionalData")]
    public Dictionary<string, string>? AdditionalData { get; set; }

    /// <summary>
    /// The `customerData` fields Payabli uses to match an existing customer. Up to 20.
    /// </summary>
    [JsonPropertyName("identifierFields")]
    public IEnumerable<string>? IdentifierFields { get; set; }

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
