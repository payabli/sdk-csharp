using NUnit.Framework;
using PayabliApi;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Device;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateStatusTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "deviceStatus": 0
            }
            """;

        const string mockResponse = """
            {
              "responseCode": 1,
              "pageIdentifier": "",
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "deviceId": "499585-389fj484-3jcj8hj3",
                "deviceStatus": 0,
                "message": "Device deactivated"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/Device/status/8cfec329267/499585-389fj484-3jcj8hj3")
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

        var response = await Client.Device.UpdateStatusAsync(
            "8cfec329267",
            "499585-389fj484-3jcj8hj3",
            new DeviceStatusRequest { DeviceStatus = 0 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "deviceStatus": 1
            }
            """;

        const string mockResponse = """
            {
              "responseCode": 1,
              "pageIdentifier": "",
              "roomId": 0,
              "isSuccess": true,
              "responseText": "Success",
              "responseData": {
                "deviceId": "499585-389fj484-3jcj8hj3",
                "deviceStatus": 1,
                "message": "Device activated"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/Device/status/8cfec329267/499585-389fj484-3jcj8hj3")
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

        var response = await Client.Device.UpdateStatusAsync(
            "8cfec329267",
            "499585-389fj484-3jcj8hj3",
            new DeviceStatusRequest { DeviceStatus = 1 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
