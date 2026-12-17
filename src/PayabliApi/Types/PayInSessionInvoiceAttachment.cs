using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// A file attached to the invoice. Provide the file as a URL in `furl` or as base64 content in `fContent`.
/// </summary>
[Serializable]
public record PayInSessionInvoiceAttachment : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The file type, such as `pdf`.
    /// </summary>
    [JsonPropertyName("ftype")]
    public string? Ftype { get; set; }

    /// <summary>
    /// The file name.
    /// </summary>
    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    /// <summary>
    /// A description of the file.
    /// </summary>
    [JsonPropertyName("fileDescriptor")]
    public string? FileDescriptor { get; set; }

    /// <summary>
    /// A URL where the file can be downloaded.
    /// </summary>
    [JsonPropertyName("furl")]
    public string? Furl { get; set; }

    /// <summary>
    /// The file's content, base64-encoded. Up to about 1.5 MB per file.
    /// </summary>
    [JsonPropertyName("fContent")]
    public string? FContent { get; set; }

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
