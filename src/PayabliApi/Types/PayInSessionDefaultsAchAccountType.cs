using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PayInSessionDefaultsAchAccountType.PayInSessionDefaultsAchAccountTypeSerializer)
)]
[Serializable]
public readonly record struct PayInSessionDefaultsAchAccountType : IStringEnum
{
    public static readonly PayInSessionDefaultsAchAccountType Checking = new(Values.Checking);

    public static readonly PayInSessionDefaultsAchAccountType Savings = new(Values.Savings);

    public PayInSessionDefaultsAchAccountType(string value)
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
    public static PayInSessionDefaultsAchAccountType FromCustom(string value)
    {
        return new PayInSessionDefaultsAchAccountType(value);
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

    public static bool operator ==(PayInSessionDefaultsAchAccountType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionDefaultsAchAccountType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionDefaultsAchAccountType value) => value.Value;

    public static explicit operator PayInSessionDefaultsAchAccountType(string value) => new(value);

    internal class PayInSessionDefaultsAchAccountTypeSerializer
        : JsonConverter<PayInSessionDefaultsAchAccountType>
    {
        public override PayInSessionDefaultsAchAccountType Read(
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
            return new PayInSessionDefaultsAchAccountType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionDefaultsAchAccountType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionDefaultsAchAccountType ReadAsPropertyName(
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
            return new PayInSessionDefaultsAchAccountType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionDefaultsAchAccountType value,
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
        public const string Checking = "checking";

        public const string Savings = "savings";
    }
}
