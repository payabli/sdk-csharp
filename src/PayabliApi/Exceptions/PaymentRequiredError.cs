namespace PayabliApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class PaymentRequiredError(object body, PayabliApi.RawResponse? rawResponse = null)
    : PayabliApiClientApiException("PaymentRequiredError", 402, body, rawResponse: rawResponse);
