using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// Body of a `401` response. Which fields it has depends on why the
/// request failed. A request with no credentials, or with an invalid or
/// expired OAuth access token, gets a `401` with no body.
/// </summary>
[Serializable]
public record UnauthorizedErrorBody : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Returned when the API token in the `requestToken` header isn't
    /// valid. Always `Unauthorized`.
    /// </summary>
    [JsonPropertyName("explanation")]
    public string? Explanation { get; set; }

    /// <summary>
    /// Returned when the API token in the `requestToken` header isn't
    /// valid. Tells you to send a valid API token.
    /// </summary>
    [JsonPropertyName("todoAction")]
    public string? TodoAction { get; set; }

    /// <summary>
    /// Returned when the API token in the `requestToken` header isn't
    /// valid. Always `null`.
    /// </summary>
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; set; }

    /// <summary>
    /// Returned when the credentials are valid but the request is outside
    /// the token's scope. Always `9001`. See
    /// [Access scope](/developers/authentication#access-scope).
    /// </summary>
    [JsonPropertyName("responseCode")]
    public int? ResponseCode { get; set; }

    /// <summary>
    /// Returned with `responseCode`. Always `null`.
    /// </summary>
    [JsonPropertyName("pageIdentifier")]
    public string? PageIdentifier { get; set; }

    /// <summary>
    /// Returned with `responseCode`. Always `0`.
    /// </summary>
    [JsonPropertyName("roomId")]
    public long? RoomId { get; set; }

    /// <summary>
    /// Returned with `responseCode`. Always `false`.
    /// </summary>
    [JsonPropertyName("isSuccess")]
    public bool? IsSuccess { get; set; }

    /// <summary>
    /// Returned with `responseCode`, where it's `Error` or an empty string.
    /// Some endpoints return only this field, with the value
    /// `Invalid Authorization Token`.
    /// </summary>
    [JsonPropertyName("responseText")]
    public string? ResponseText { get; set; }

    /// <summary>
    /// Returned with `responseCode`. Describes the error.
    /// </summary>
    [JsonPropertyName("responseData")]
    public UnauthorizedErrorBodyResponseData? ResponseData { get; set; }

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
