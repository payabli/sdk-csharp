namespace PayabliApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class UnauthorizedError(object body, PayabliApi.RawResponse? rawResponse = null)
    : PayabliApiClientApiException("UnauthorizedError", 401, body, rawResponse: rawResponse);
