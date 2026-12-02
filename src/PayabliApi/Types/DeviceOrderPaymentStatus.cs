using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(DeviceOrderPaymentStatus.DeviceOrderPaymentStatusSerializer))]
[Serializable]
public readonly record struct DeviceOrderPaymentStatus : IStringEnum
{
    public static readonly DeviceOrderPaymentStatus Pending = new(Values.Pending);

    public static readonly DeviceOrderPaymentStatus Paid = new(Values.Paid);

    public static readonly DeviceOrderPaymentStatus Voided = new(Values.Voided);

    public static readonly DeviceOrderPaymentStatus Refunded = new(Values.Refunded);

    public DeviceOrderPaymentStatus(string value)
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
    public static DeviceOrderPaymentStatus FromCustom(string value)
    {
        return new DeviceOrderPaymentStatus(value);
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

    public static bool operator ==(DeviceOrderPaymentStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DeviceOrderPaymentStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DeviceOrderPaymentStatus value) => value.Value;

    public static explicit operator DeviceOrderPaymentStatus(string value) => new(value);

    internal class DeviceOrderPaymentStatusSerializer : JsonConverter<DeviceOrderPaymentStatus>
    {
        public override DeviceOrderPaymentStatus Read(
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
            return new DeviceOrderPaymentStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DeviceOrderPaymentStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DeviceOrderPaymentStatus ReadAsPropertyName(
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
            return new DeviceOrderPaymentStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DeviceOrderPaymentStatus value,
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
        public const string Pending = "Pending";

        public const string Paid = "Paid";

        public const string Voided = "Voided";

        public const string Refunded = "Refunded";
    }
}
