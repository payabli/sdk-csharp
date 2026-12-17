using PayabliApi.Core;

namespace PayabliApi;

public partial class PayabliApiClient : IPayabliApiClient
{
    private readonly RawClient _client;

    public PayabliApiClient(
        string? clientId = null,
        string? clientSecret = null,
        string? apiKey = null,
        ClientOptions? clientOptions = null
    )
    {
        clientId ??= Environment.GetEnvironmentVariable("OAUTH_CLIENT_ID");
        clientSecret ??= Environment.GetEnvironmentVariable("OAUTH_CLIENT_SECRET");
        clientOptions ??= new ClientOptions();
        var platformHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "X-Fern-Language", "C#" },
                { "X-Fern-SDK-Name", "PayabliApi" },
                { "X-Fern-SDK-Version", global::PayabliApi.Version.Current },
                { "User-Agent", "PayabliApi/1.1.25" },
            }
        );
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        if (clientId != null && clientSecret != null)
        {
            var tokenProvider = new OAuthTokenProvider(
                clientId,
                clientSecret,
                new TokenClient(new RawClient(clientOptions))
            );
            var oauthAuthHeaders = new Headers();
            oauthAuthHeaders["Authorization"] =
                new Func<global::System.Threading.Tasks.ValueTask<string>>(async () =>
                    await tokenProvider.GetAccessTokenAsync().ConfigureAwait(false)
                );
            clientOptionsWithAuth.AuthHeaderSchemes["BearerAuth"] = oauthAuthHeaders;
        }
        if (apiKey != null)
        {
            clientOptionsWithAuth.AuthHeaderSchemes["APIKeyAuth"] = new Headers(
                new Dictionary<string, string>() { { "requestToken", apiKey } }
            );
        }
        _client = new RawClient(clientOptionsWithAuth);
        Bill = new BillClient(_client);
        Customer = new CustomerClient(_client);
        CheckCapture = new CheckCaptureClient(_client);
        MoneyIn = new MoneyInClient(_client);
        Token = new TokenClient(_client);
        Session = new SessionClient(_client);
        Subscription = new SubscriptionClient(_client);
        Invoice = new InvoiceClient(_client);
        PaymentLink = new PaymentLinkClient(_client);
        TokenStorage = new TokenStorageClient(_client);
        Paypoint = new PaypointClient(_client);
        HostedPaymentPages = new HostedPaymentPagesClient(_client);
        PaymentMethodDomain = new PaymentMethodDomainClient(_client);
        Import = new ImportClient(_client);
        Query = new QueryClient(_client);
        Ocr = new OcrClient(_client);
        Notificationlogs = new NotificationlogsClient(_client);
        Device = new DeviceClient(_client);
        Taptopay = new TaptopayClient(_client);
        DeviceOrder = new DeviceOrderClient(_client);
        Cloud = new CloudClient(_client);
        LineItem = new LineItemClient(_client);
        Businesses = new BusinessesClient(_client);
        People = new PeopleClient(_client);
        Paypoints = new PaypointsClient(_client);
        Organizations = new OrganizationsClient(_client);
        PaymentMethods = new PaymentMethodsClient(_client);
        BoardingTemplates = new BoardingTemplatesClient(_client);
        Applications = new ApplicationsClient(_client);
        Boarding = new BoardingClient(_client);
        Templates = new TemplatesClient(_client);
        Export = new ExportClient(_client);
        Organization = new OrganizationClient(_client);
        Management = new ManagementClient(_client);
        Statistic = new StatisticClient(_client);
        Notification = new NotificationClient(_client);
        User = new UserClient(_client);
        Vendor = new VendorClient(_client);
        GhostCard = new GhostCardClient(_client);
        MoneyOut = new MoneyOutClient(_client);
        Funding = new FundingClient(_client);
        Wallet = new WalletClient(_client);
        PayoutSubscription = new PayoutSubscriptionClient(_client);
        ChargeBacks = new ChargeBacksClient(_client);
        CaseManagement = new CaseManagementClient(_client);
        Billing = new BillingClient(_client);
    }

    public IBillClient Bill { get; }

    public ICustomerClient Customer { get; }

    public ICheckCaptureClient CheckCapture { get; }

    public IMoneyInClient MoneyIn { get; }

    public ITokenClient Token { get; }

    public ISessionClient Session { get; }

    public ISubscriptionClient Subscription { get; }

    public IInvoiceClient Invoice { get; }

    public IPaymentLinkClient PaymentLink { get; }

    public ITokenStorageClient TokenStorage { get; }

    public IPaypointClient Paypoint { get; }

    public IHostedPaymentPagesClient HostedPaymentPages { get; }

    public IPaymentMethodDomainClient PaymentMethodDomain { get; }

    public IImportClient Import { get; }

    public IQueryClient Query { get; }

    public IOcrClient Ocr { get; }

    public INotificationlogsClient Notificationlogs { get; }

    public IDeviceClient Device { get; }

    public ITaptopayClient Taptopay { get; }

    public IDeviceOrderClient DeviceOrder { get; }

    public ICloudClient Cloud { get; }

    public ILineItemClient LineItem { get; }

    public IBusinessesClient Businesses { get; }

    public IPeopleClient People { get; }

    public IPaypointsClient Paypoints { get; }

    public IOrganizationsClient Organizations { get; }

    public IPaymentMethodsClient PaymentMethods { get; }

    public IBoardingTemplatesClient BoardingTemplates { get; }

    public IApplicationsClient Applications { get; }

    public IBoardingClient Boarding { get; }

    public ITemplatesClient Templates { get; }

    public IExportClient Export { get; }

    public IOrganizationClient Organization { get; }

    public IManagementClient Management { get; }

    public IStatisticClient Statistic { get; }

    public INotificationClient Notification { get; }

    public IUserClient User { get; }

    public IVendorClient Vendor { get; }

    public IGhostCardClient GhostCard { get; }

    public IMoneyOutClient MoneyOut { get; }

    public IFundingClient Funding { get; }

    public IWalletClient Wallet { get; }

    public IPayoutSubscriptionClient PayoutSubscription { get; }

    public IChargeBacksClient ChargeBacks { get; }

    public ICaseManagementClient CaseManagement { get; }

    public IBillingClient Billing { get; }
}
