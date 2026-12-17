using global::System.Text.Json;
using PayabliApi.Core;

namespace PayabliApi;

public partial class SessionClient : ISessionClient
{
    private readonly RawClient _client;

    internal SessionClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<SessionInitResponse>> InitSessionAsyncCore(
        string entry,
        InitSessionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new PayabliApi.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new PayabliApi.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.GetAuthHeadersForEndpoint(new[] { new[] { "BearerAuth" } }))
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = string.Format(
                        "v2/{0}/Session/init",
                        ValueConvert.ToPathParameterString(entry)
                    ),
                    Body = request,
                    QueryString = _queryString,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<SessionInitResponse>(responseBody)!;
                return new WithRawResponse<SessionInitResponse>()
                {
                    Data = responseData,
                    RawResponse = new PayabliApi.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new PayabliApiClientApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new PayabliApi.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new PayabliApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<UnauthorizedErrorBody>(responseBody),
                            rawResponse: new PayabliApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new PayabliApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 500:
                        throw new InternalServerError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new PayabliApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new PayabliApiClientApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new PayabliApi.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <summary>
    /// Initializes an embedded component session with the specified
    /// configuration. Call it from your server right before you show the
    /// component, then send the response's `data` object to your page
    /// unchanged and pass it to the components SDK. See the
    /// [Embedded components overview](/guides/embedded-components-overview)
    /// for the full architecture.
    /// </summary>
    /// <example><code>
    /// await client.Session.InitSessionAsync(
    ///     "8cfec329267",
    ///     new InitSessionRequest
    ///     {
    ///         EntryPoint = "8cfec329267",
    ///         AllowedParentOrigins = new List&lt;string&gt;() { "https://checkout.example.com" },
    ///         Components = new List&lt;SessionComponent&gt;()
    ///         {
    ///             new SessionComponent
    ///             {
    ///                 Type = SessionComponentType.Payin,
    ///                 Config = new PayInSessionConfig
    ///                 {
    ///                     Operation = PayInSessionConfigOperation.Pay,
    ///                     Methods = new List&lt;PayInSessionConfigMethodsItem&gt;()
    ///                     {
    ///                         PayInSessionConfigMethodsItem.Card,
    ///                         PayInSessionConfigMethodsItem.Ach,
    ///                     },
    ///                     PaymentDetails = new PayInSessionPaymentDetails
    ///                     {
    ///                         TotalAmount = 25,
    ///                         Currency = PayInSessionPaymentDetailsCurrency.Usd,
    ///                     },
    ///                     CustomerData = new PayInSessionCustomerData
    ///                     {
    ///                         FirstName = "Jane",
    ///                         LastName = "Doe",
    ///                         CustomerNumber = "C-90010",
    ///                     },
    ///                 },
    ///             },
    ///         },
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<SessionInitResponse> InitSessionAsync(
        string entry,
        InitSessionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<SessionInitResponse>(
            InitSessionAsyncCore(entry, request, options, cancellationToken)
        );
    }
}
