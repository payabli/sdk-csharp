using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PayInSessionTokenizationCustomerMode.PayInSessionTokenizationCustomerModeSerializer)
)]
[Serializable]
public readonly record struct PayInSessionTokenizationCustomerMode : IStringEnum
{
    public static readonly PayInSessionTokenizationCustomerMode Anonymous = new(Values.Anonymous);

    public static readonly PayInSessionTokenizationCustomerMode Customer = new(Values.Customer);

    public PayInSessionTokenizationCustomerMode(string value)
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
    public static PayInSessionTokenizationCustomerMode FromCustom(string value)
    {
        return new PayInSessionTokenizationCustomerMode(value);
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

    public static bool operator ==(PayInSessionTokenizationCustomerMode value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionTokenizationCustomerMode value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionTokenizationCustomerMode value) =>
        value.Value;

    public static explicit operator PayInSessionTokenizationCustomerMode(string value) =>
        new(value);

    internal class PayInSessionTokenizationCustomerModeSerializer
        : JsonConverter<PayInSessionTokenizationCustomerMode>
    {
        public override PayInSessionTokenizationCustomerMode Read(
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
            return new PayInSessionTokenizationCustomerMode(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionTokenizationCustomerMode value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionTokenizationCustomerMode ReadAsPropertyName(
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
            return new PayInSessionTokenizationCustomerMode(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionTokenizationCustomerMode value,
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
        public const string Anonymous = "anonymous";

        public const string Customer = "customer";
    }
}
