using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(DeviceOrderStatus.DeviceOrderStatusSerializer))]
[Serializable]
public readonly record struct DeviceOrderStatus : IStringEnum
{
    public static readonly DeviceOrderStatus Placed = new(Values.Placed);

    public static readonly DeviceOrderStatus Paid = new(Values.Paid);

    public static readonly DeviceOrderStatus Initiated = new(Values.Initiated);

    public static readonly DeviceOrderStatus Dispatched = new(Values.Dispatched);

    public static readonly DeviceOrderStatus Delivered = new(Values.Delivered);

    public static readonly DeviceOrderStatus Canceled = new(Values.Canceled);

    public DeviceOrderStatus(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static DeviceOrderStatus FromCustom(string value)
    {
        return new DeviceOrderStatus(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(DeviceOrderStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DeviceOrderStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DeviceOrderStatus value) => value.Value;

    public static explicit operator DeviceOrderStatus(string value) => new(value);

    internal class DeviceOrderStatusSerializer : JsonConverter<DeviceOrderStatus>
    {
        public override DeviceOrderStatus Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new DeviceOrderStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DeviceOrderStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DeviceOrderStatus ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new DeviceOrderStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DeviceOrderStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Placed = "Placed";

        public const string Paid = "Paid";

        public const string Initiated = "Initiated";

        public const string Dispatched = "Dispatched";

        public const string Delivered = "Delivered";

        public const string Canceled = "Canceled";
    }
}
