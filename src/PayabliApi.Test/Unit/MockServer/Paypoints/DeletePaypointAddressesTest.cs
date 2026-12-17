using NUnit.Framework;
using PayabliApi.Test.Unit.MockServer;
using PayabliApi.Test.Utils;

namespace PayabliApi.Test.Unit.MockServer.Paypoints;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DeletePaypointAddressesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "success": true,
              "message": "Location addresses removed",
              "traceId": "0HNP8M3LB1GJU:0000009C",
              "data": {
                "addresses": [],
                "locationAddress": {
                  "businessAddressReference": "019fed1a-84a6-7043-a6c0-e8aa2d4bec36",
                  "type": "legal",
                  "location": "office",
                  "addressLine1": "200 Sesame Blvd",
                  "addressLine2": "Suite 150",
                  "cityLocality": "New York",
                  "stateProvince": "NY",
                  "postalCode": "10001",
                  "country": "US"
                },
                "locationSource": "business",
                "_links": {
                  "self": "/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3/addresses",
                  "paypoint": "/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3"
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/paypoints/019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3/addresses")
                    .WithHeader("Authorization", "*")
                    .WithHeader("requestToken", "*", WireMock.Matchers.MatchBehaviour.RejectOnMatch)
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Paypoints.DeletePaypointAddressesAsync(
            "019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
