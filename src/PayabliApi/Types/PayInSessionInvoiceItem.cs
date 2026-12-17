using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// One line item on the invoice.
/// </summary>
[Serializable]
public record PayInSessionInvoiceItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The item's product code.
    /// </summary>
    [JsonPropertyName("itemProductCode")]
    public string? ItemProductCode { get; set; }

    /// <summary>
    /// The item's product name.
    /// </summary>
    [JsonPropertyName("itemProductName")]
    public string? ItemProductName { get; set; }

    /// <summary>
    /// A description of the item.
    /// </summary>
    [JsonPropertyName("itemDescription")]
    public string? ItemDescription { get; set; }

    /// <summary>
    /// The item's commodity code.
    /// </summary>
    [JsonPropertyName("itemCommodityCode")]
    public string? ItemCommodityCode { get; set; }

    /// <summary>
    /// The item's unit of measure.
    /// </summary>
    [JsonPropertyName("itemUnitOfMeasure")]
    public string? ItemUnitOfMeasure { get; set; }

    /// <summary>
    /// The item's unit cost.
    /// </summary>
    [JsonPropertyName("itemCost")]
    public double? ItemCost { get; set; }

    /// <summary>
    /// The item quantity.
    /// </summary>
    [JsonPropertyName("itemQty")]
    public int? ItemQty { get; set; }

    /// <summary>
    /// The item mode.
    /// </summary>
    [JsonPropertyName("itemMode")]
    public int? ItemMode { get; set; }

    /// <summary>
    /// The item's categories.
    /// </summary>
    [JsonPropertyName("itemCategories")]
    public IEnumerable<string>? ItemCategories { get; set; }

    /// <summary>
    /// The line total for the item.
    /// </summary>
    [JsonPropertyName("itemTotalAmount")]
    public double? ItemTotalAmount { get; set; }

    /// <summary>
    /// The item's tax amount.
    /// </summary>
    [JsonPropertyName("itemTaxAmount")]
    public double? ItemTaxAmount { get; set; }

    /// <summary>
    /// The item's tax rate.
    /// </summary>
    [JsonPropertyName("itemTaxRate")]
    public double? ItemTaxRate { get; set; }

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
