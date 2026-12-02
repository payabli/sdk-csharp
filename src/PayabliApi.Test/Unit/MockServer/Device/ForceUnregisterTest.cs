using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Device;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ForceUnregisterTest : BaseMockServerTest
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
                "deviceStatus": 5,
                "message": "Device unregistered"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/Device/unregister/force/8cfec329267/499585-389fj484-3jcj8hj3")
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

        var response = await Client.Device.ForceUnregisterAsync(
            "8cfec329267",
            "499585-389fj484-3jcj8hj3"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
