using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Session;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class InitSessionTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "entryPoint": "8cfec329267",
              "allowedParentOrigins": [
                "https://checkout.example.com"
              ],
              "components": [
                {
                  "type": "payin",
                  "config": {
                    "operation": "pay",
                    "methods": [
                      "card",
                      "ach"
                    ],
                    "paymentDetails": {
                      "totalAmount": 25,
                      "currency": "USD"
                    },
                    "customerData": {
                      "firstName": "Jane",
                      "lastName": "Doe",
                      "customerNumber": "C-90010"
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "success": true,
              "data": {}
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/8cfec329267/Session/init")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Session.InitSessionAsync(
            "8cfec329267",
            new InitSessionRequest
            {
                EntryPoint = "8cfec329267",
                AllowedParentOrigins = new List<string>() { "https://checkout.example.com" },
                Components = new List<SessionComponent>()
                {
                    new SessionComponent
                    {
                        Type = SessionComponentType.Payin,
                        Config = new PayInSessionConfig
                        {
                            Operation = PayInSessionConfigOperation.Pay,
                            Methods = new List<PayInSessionConfigMethodsItem>()
                            {
                                PayInSessionConfigMethodsItem.Card,
                                PayInSessionConfigMethodsItem.Ach,
                            },
                            PaymentDetails = new PayInSessionPaymentDetails
                            {
                                TotalAmount = 25,
                                Currency = PayInSessionPaymentDetailsCurrency.Usd,
                            },
                            CustomerData = new PayInSessionCustomerData
                            {
                                FirstName = "Jane",
                                LastName = "Doe",
                                CustomerNumber = "C-90010",
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "entryPoint": "8cfec329267",
              "allowedParentOrigins": [
                "https://checkout.example.com"
              ],
              "components": [
                {
                  "type": "payin",
                  "config": {
                    "operation": "tokenize",
                    "methods": [
                      "card",
                      "ach"
                    ],
                    "tokenization": {
                      "lifetime": "permanent",
                      "customerMode": "customer"
                    },
                    "customerData": {
                      "firstName": "Jane",
                      "lastName": "Doe",
                      "customerNumber": "C-90010"
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "success": true,
              "data": {}
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/8cfec329267/Session/init")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Session.InitSessionAsync(
            "8cfec329267",
            new InitSessionRequest
            {
                EntryPoint = "8cfec329267",
                AllowedParentOrigins = new List<string>() { "https://checkout.example.com" },
                Components = new List<SessionComponent>()
                {
                    new SessionComponent
                    {
                        Type = SessionComponentType.Payin,
                        Config = new PayInSessionConfig
                        {
                            Operation = PayInSessionConfigOperation.Tokenize,
                            Methods = new List<PayInSessionConfigMethodsItem>()
                            {
                                PayInSessionConfigMethodsItem.Card,
                                PayInSessionConfigMethodsItem.Ach,
                            },
                            Tokenization = new PayInSessionTokenization
                            {
                                Lifetime = PayInSessionTokenizationLifetime.Permanent,
                                CustomerMode = PayInSessionTokenizationCustomerMode.Customer,
                            },
                            CustomerData = new PayInSessionCustomerData
                            {
                                FirstName = "Jane",
                                LastName = "Doe",
                                CustomerNumber = "C-90010",
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
