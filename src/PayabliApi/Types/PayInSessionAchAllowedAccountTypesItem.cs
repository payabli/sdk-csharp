using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using PayabliApi.Core;

namespace PayabliApi;

[JsonConverter(
    typeof(PayInSessionAchAllowedAccountTypesItem.PayInSessionAchAllowedAccountTypesItemSerializer)
)]
[Serializable]
public readonly record struct PayInSessionAchAllowedAccountTypesItem : IStringEnum
{
    public static readonly PayInSessionAchAllowedAccountTypesItem Checking = new(Values.Checking);

    public static readonly PayInSessionAchAllowedAccountTypesItem Savings = new(Values.Savings);

    public PayInSessionAchAllowedAccountTypesItem(string value)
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
    public static PayInSessionAchAllowedAccountTypesItem FromCustom(string value)
    {
        return new PayInSessionAchAllowedAccountTypesItem(value);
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

    public static bool operator ==(PayInSessionAchAllowedAccountTypesItem value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PayInSessionAchAllowedAccountTypesItem value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PayInSessionAchAllowedAccountTypesItem value) =>
        value.Value;

    public static explicit operator PayInSessionAchAllowedAccountTypesItem(string value) =>
        new(value);

    internal class PayInSessionAchAllowedAccountTypesItemSerializer
        : JsonConverter<PayInSessionAchAllowedAccountTypesItem>
    {
        public override PayInSessionAchAllowedAccountTypesItem Read(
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
            return new PayInSessionAchAllowedAccountTypesItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PayInSessionAchAllowedAccountTypesItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PayInSessionAchAllowedAccountTypesItem ReadAsPropertyName(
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
            return new PayInSessionAchAllowedAccountTypesItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PayInSessionAchAllowedAccountTypesItem value,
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
