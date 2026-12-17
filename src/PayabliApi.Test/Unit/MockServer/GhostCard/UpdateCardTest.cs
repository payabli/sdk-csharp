using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.GhostCard;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateCardTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "cardToken": "gc_abc123def456",
              "status": "Inactive"
            }
            """;

        const string mockResponse = """
            {
              "responseText": "Success",
              "isSuccess": true,
              "responseData": {
                "authCode": null,
                "referenceId": "gc_abc123def456",
                "resultCode": 1,
                "resultText": "Card updated successfully",
                "avsResponseText": null,
                "cvvResponseText": null,
                "customerId": null,
                "vendorId": null,
                "methodReferenceId": null
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/MoneyOutCard/card/8cfec329267")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.GhostCard.UpdateCardAsync(
            "8cfec329267",
            new UpdateCardRequestBody
            {
                CardToken = "gc_abc123def456",
                Status = CardStatus.Inactive,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "cardToken": "gc_abc123def456",
              "status": "Active"
            }
            """;

        const string mockResponse = """
            {
              "responseText": "Success",
              "isSuccess": true,
              "responseData": {
                "authCode": null,
                "referenceId": "gc_abc123def456",
                "resultCode": 1,
                "resultText": "Card updated successfully",
                "avsResponseText": null,
                "cvvResponseText": null,
                "customerId": null,
                "vendorId": null,
                "methodReferenceId": null
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/MoneyOutCard/card/8cfec329267")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.GhostCard.UpdateCardAsync(
            "8cfec329267",
            new UpdateCardRequestBody { CardToken = "gc_abc123def456", Status = CardStatus.Active }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string requestJson = """
            {
              "cardToken": "gc_abc123def456",
              "status": "Cancelled"
            }
            """;

        const string mockResponse = """
            {
              "responseText": "Success",
              "isSuccess": true,
              "responseData": {
                "authCode": null,
                "referenceId": "gc_abc123def456",
                "resultCode": 1,
                "resultText": "Card updated successfully",
                "avsResponseText": null,
                "cvvResponseText": null,
                "customerId": null,
                "vendorId": null,
                "methodReferenceId": null
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/MoneyOutCard/card/8cfec329267")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.GhostCard.UpdateCardAsync(
            "8cfec329267",
            new UpdateCardRequestBody
            {
                CardToken = "gc_abc123def456",
                Status = CardStatus.Cancelled,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string requestJson = """
            {
              "cardToken": "20231206142225226104",
              "status": "Cancelled"
            }
            """;

        const string mockResponse = """
            {
              "isSuccess": true,
              "responseText": "Success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/MoneyOutCard/card/8cfec329267")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.GhostCard.UpdateCardAsync(
            "8cfec329267",
            new UpdateCardRequestBody
            {
                CardToken = "20231206142225226104",
                Status = CardStatus.Cancelled,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
