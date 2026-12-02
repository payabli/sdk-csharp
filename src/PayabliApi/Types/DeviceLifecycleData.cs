using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

/// <summary>
/// The device and its status after the request.
/// </summary>
[Serializable]
public record DeviceLifecycleData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The device's ID.
    /// </summary>
    [JsonPropertyName("deviceId")]
    public required string DeviceId { get; set; }

    /// <summary>
    /// The device's lifecycle status after the request:
    ///
    /// - `0`: Inactive
    /// - `1`: Active
    /// - `4`: Unregistering
    /// - `5`: Unregistered
    /// </summary>
    [JsonPropertyName("deviceStatus")]
    public required int DeviceStatus { get; set; }

    /// <summary>
    /// The ID of the command Payabli sent to the device. Returned only when
    /// the request sends a command to the device, such as when you start an
    /// unregistration. Otherwise `null`.
    /// </summary>
    [JsonPropertyName("correlationId")]
    public string? CorrelationId { get; set; }

    /// <summary>
    /// A short description of what happened, such as `Device deactivated`.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }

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
