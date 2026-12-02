using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Device;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UnregisterTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "responseCode": 1,
              "pageIdentifier": "",
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "deviceId": "499585-389fj484-3jcj8hj3",
                "deviceStatus": 4,
                "correlationId": "3b7e1f52-9c4d-4a8e-b2f6-0d5c8a1e7f94",
                "message": "Unregistration requested"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/Device/unregister/8cfec329267/499585-389fj484-3jcj8hj3")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .UsingPost()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Device.UnregisterAsync(
            "8cfec329267",
            "499585-389fj484-3jcj8hj3"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
