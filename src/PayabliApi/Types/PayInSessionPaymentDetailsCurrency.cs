using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PayInSessionPaymentDetailsCurrency.PayInSessionPaymentDetailsCurrencySerializer)
)]
[Serializable]
public readonly record struct PayInSessionPaymentDetailsCurrency : IStringEnum
{
    public static readonly PayInSessionPaymentDetailsCurrency Usd = new(Values.Usd);

    public static readonly PayInSessionPaymentDetailsCurrency Cad = new(Values.Cad);

    public PayInSessionPaymentDetailsCurrency(string value)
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
    public static PayInSessionPaymentDetailsCurrency FromCustom(string value)
    {
        return new PayInSessionPaymentDetailsCurrency(value);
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

    public static bool operator ==(PayInSessionPaymentDetailsCurrency value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionPaymentDetailsCurrency value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionPaymentDetailsCurrency value) => value.Value;

    public static explicit operator PayInSessionPaymentDetailsCurrency(string value) => new(value);

    internal class PayInSessionPaymentDetailsCurrencySerializer
        : JsonConverter<PayInSessionPaymentDetailsCurrency>
    {
        public override PayInSessionPaymentDetailsCurrency Read(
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
            return new PayInSessionPaymentDetailsCurrency(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionPaymentDetailsCurrency value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionPaymentDetailsCurrency ReadAsPropertyName(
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
            return new PayInSessionPaymentDetailsCurrency(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionPaymentDetailsCurrency value,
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
        public const string Usd = "USD";

        public const string Cad = "CAD";
    }
}
