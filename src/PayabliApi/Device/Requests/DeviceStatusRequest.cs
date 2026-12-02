using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[Serializable]
public record DeviceStatusRequest
{
    /// <summary>
    /// The status to move the device to:
    ///
    /// - `0`: Inactive. Deactivates the device.
    /// - `1`: Active. Activates a deactivated device.
    /// </summary>
    [JsonPropertyName("deviceStatus")]
    public required int DeviceStatus { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
