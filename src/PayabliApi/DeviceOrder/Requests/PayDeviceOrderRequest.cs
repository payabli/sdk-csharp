using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record PayDeviceOrderRequest
{
    /// <summary>
    /// The temporary token ID that the embedded component returns in
    /// `referenceId`. A temporary token can be used only once, even when the
    /// card is declined. After a decline, tokenize the card again and send the
    /// new ID.
    /// </summary>
    [JsonPropertyName("storedMethodId")]
    public required string StoredMethodId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
