using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(typeof(PayInSessionConfigOperation.PayInSessionConfigOperationSerializer))]
[Serializable]
public readonly record struct PayInSessionConfigOperation : IStringEnum
{
    public static readonly PayInSessionConfigOperation Pay = new(Values.Pay);

    public static readonly PayInSessionConfigOperation Auth = new(Values.Auth);

    public static readonly PayInSessionConfigOperation Tokenize = new(Values.Tokenize);

    public static readonly PayInSessionConfigOperation Autopay = new(Values.Autopay);

    public PayInSessionConfigOperation(string value)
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
    public static PayInSessionConfigOperation FromCustom(string value)
    {
        return new PayInSessionConfigOperation(value);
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

    public static bool operator ==(PayInSessionConfigOperation value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionConfigOperation value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionConfigOperation value) => value.Value;

    public static explicit operator PayInSessionConfigOperation(string value) => new(value);

    internal class PayInSessionConfigOperationSerializer
        : JsonConverter<PayInSessionConfigOperation>
    {
        public override PayInSessionConfigOperation Read(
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
            return new PayInSessionConfigOperation(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionConfigOperation value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionConfigOperation ReadAsPropertyName(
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
            return new PayInSessionConfigOperation(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionConfigOperation value,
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
        public const string Pay = "pay";

        public const string Auth = "auth";

        public const string Tokenize = "tokenize";

        public const string Autopay = "autopay";
    }
}
