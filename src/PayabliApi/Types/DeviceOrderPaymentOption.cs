using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(DeviceOrderPaymentOption.DeviceOrderPaymentOptionSerializer))]
[Serializable]
public readonly record struct DeviceOrderPaymentOption : IStringEnum
{
    public static readonly DeviceOrderPaymentOption PayNow = new(Values.PayNow);

    public DeviceOrderPaymentOption(string value)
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
    public static DeviceOrderPaymentOption FromCustom(string value)
    {
        return new DeviceOrderPaymentOption(value);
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

    public static bool operator ==(DeviceOrderPaymentOption value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DeviceOrderPaymentOption value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DeviceOrderPaymentOption value) => value.Value;

    public static explicit operator DeviceOrderPaymentOption(string value) => new(value);

    internal class DeviceOrderPaymentOptionSerializer : JsonConverter<DeviceOrderPaymentOption>
    {
        public override DeviceOrderPaymentOption Read(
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
            return new DeviceOrderPaymentOption(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DeviceOrderPaymentOption value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DeviceOrderPaymentOption ReadAsPropertyName(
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
            return new DeviceOrderPaymentOption(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DeviceOrderPaymentOption value,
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
        public const string PayNow = "PayNow";
    }
}
