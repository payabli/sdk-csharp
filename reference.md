# Reference
## Bill
<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">AddBillAsync</a>(entry, AddBillRequest { ... }) -> WithRawResponseTask&lt;BillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a bill in an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.AddBillAsync(
    "8cfec329267",
    new AddBillRequest
    {
        Body = new BillOutData
        {
            BillNumber = "ABC-123",
            NetAmount = 3762.87,
            BillDate = new DateOnly(2024, 7, 1),
            DueDate = new DateOnly(2024, 7, 1),
            Comments = "Deposit for materials",
            BillItems = new List<BillItem>()
            {
                new BillItem
                {
                    ItemProductCode = "M-DEPOSIT",
                    ItemProductName = "Materials deposit",
                    ItemDescription = "Deposit for materials",
                    ItemCommodityCode = "010",
                    ItemUnitOfMeasure = "SqFt",
                    ItemCost = 5,
                    ItemQty = 1,
                    ItemMode = 0,
                    ItemCategories = new List<string>() { "deposits" },
                    ItemTotalAmount = 123,
                    ItemTaxAmount = 7,
                    ItemTaxRate = 0.075,
                },
            },
            Mode = 0,
            AccountingField1 = "MyInternalId",
            Vendor = new BillOutDataVendor { VendorNumber = "VEN-123" },
            EndDate = new DateOnly(2024, 7, 1),
            Frequency = Frequency.Monthly,
            Terms = Terms.Net30,
            Status = 1,
            Attachments = new List<FileContent>()
            {
                new FileContent
                {
                    Ftype = FileContentFtype.Pdf,
                    Filename = "my-doc.pdf",
                    Furl = "https://mysite.com/my-doc.pdf",
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddBillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">GetBillAsync</a>(idBill) -> WithRawResponseTask&lt;GetBillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a bill by ID from an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.GetBillAsync(285);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">EditBillAsync</a>(idBill, BillOutData { ... }) -> WithRawResponseTask&lt;EditBillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a bill by ID. Only unpaid bills with an Active status can be updated.

When the bill is a recurring bill (`mode` is `1`), changing its total amount (`totalAmount`), due date, frequency, or end date also updates its autopay. Changing only `netAmount` doesn't change the autopay's amount. A paused autopay stays paused. Other changes, such as comments, don't affect the autopay. A schedule change needs a due date after today and an end date after the due date, or the request returns error `3211`. An end date that isn't after today returns error `3408`.

Changing `mode` has these effects:

- Setting `mode` to `1` creates the bill's autopay and removes the bill's own vendor links. If the bill is part of a vendor link that covers other payable bills, the request returns `400`. Delete that vendor link first.
- Setting `mode` to `0` deletes the bill's autopay. Canceling the bill by setting `status` to `-99` also deletes it.

You can't change the vendor of a recurring bill. Sending a different vendor returns `400`. To pay a different vendor, delete the bill and create a new one.

If the autopay can't be updated, the request returns an error and the bill isn't saved. See [Recurring bills](/guides/pay-out-autopays-overview#recurring-bills).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.EditBillAsync(
    285,
    new BillOutData { NetAmount = 3762.87, BillDate = new DateOnly(2025, 7, 1) }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `BillOutData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">DeleteBillAsync</a>(idBill) -> WithRawResponseTask&lt;BillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a bill by ID.

When the bill is a recurring bill (`mode` is `1`), Payabli deletes its autopay first. If the autopay can't be deleted, the bill isn't deleted either.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.DeleteBillAsync(285);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">GetAttachedFromBillAsync</a>(idBill, filename, GetAttachedFromBillRequest { ... }) -> WithRawResponseTask&lt;FileContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a file attached to a bill, either as a binary file or as a Base64-encoded string.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.GetAttachedFromBillAsync(
    285,
    "0_Bill.pdf",
    new GetAttachedFromBillRequest { ReturnObject = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**filename:** `string` 

The filename in Payabli. Get this from the `zipName` field
in the `DocumentsRef.filelist` array returned by
`/api/Bill/{idBill}`. Example: `0_Bill.pdf`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetAttachedFromBillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">DeleteAttachedFromBillAsync</a>(idBill, filename, DeleteAttachedFromBillRequest { ... }) -> WithRawResponseTask&lt;BillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a file attached to a bill.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.DeleteAttachedFromBillAsync(
    285,
    "0_Bill.pdf",
    new DeleteAttachedFromBillRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**filename:** `string` 

The filename in Payabli. Get this from the `zipName` field
in the `DocumentsRef.filelist` array returned by
`/api/Bill/{idBill}`. Example: `0_Bill.pdf`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteAttachedFromBillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">SendToApprovalBillAsync</a>(idBill, SendToApprovalBillRequest { ... }) -> WithRawResponseTask&lt;BillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Send a bill to a user or list of users to approve.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.SendToApprovalBillAsync(
    285,
    new SendToApprovalBillRequest
    {
        IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA",
        Body = new List<string>() { "approver@example.com" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SendToApprovalBillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">ModifyApprovalBillAsync</a>(idBill, IEnumerable&lt;string&gt; { ... }) -> WithRawResponseTask&lt;ModifyApprovalBillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the list of users the bill is sent to for approval.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.ModifyApprovalBillAsync(
    285,
    new List<string>() { "approver1@example.com", "approver2@example.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `IEnumerable<string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">SetApprovedBillAsync</a>(idBill, approved, SetApprovedBillRequest { ... }) -> WithRawResponseTask&lt;SetApprovedBillResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Approve or disapprove a bill by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.SetApprovedBillAsync(285, "true", new SetApprovedBillRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idBill:** `int` — Payabli ID for the bill. Get this ID by querying `/api/Query/bills/` for the entrypoint or the organization.
    
</dd>
</dl>

<dl>
<dd>

**approved:** `string` — String representing the approved status. Accepted values: 'true' or 'false'.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetApprovedBillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">ListBillsAsync</a>(entry, ListBillsRequest { ... }) -> WithRawResponseTask&lt;BillQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of bills for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.ListBillsAsync(
    "8cfec329267",
    new ListBillsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBillsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Bill.<a href="/src/PayabliApi/Bill/BillClient.cs">ListBillsOrgAsync</a>(orgId, ListBillsOrgRequest { ... }) -> WithRawResponseTask&lt;BillQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of bills for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Bill.ListBillsOrgAsync(
    900123,
    new ListBillsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBillsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Customer
<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">AddCustomerAsync</a>(entry, AddCustomerRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseCustomerQuery&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a customer in an entrypoint. An identifier is required to create customer records. Change your identifier settings in Settings > Custom Fields in the Payabli Portal.
If you don't include an identifier, the record is rejected.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.AddCustomerAsync(
    "8cfec329267",
    new AddCustomerRequest
    {
        Body = new CustomerData
        {
            CustomerNumber = "C-90010",
            Firstname = "Irene",
            Lastname = "Canizales",
            Address1 = "123 Bishop's Trail",
            City = "Mountain City",
            State = "TN",
            Zip = "37612",
            Country = "US",
            Email = "irene@canizalesconcrete.com",
            IdentifierFields = new List<string>() { "email" },
            TimeZone = -5,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddCustomerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">GetCustomerAsync</a>(customerId) -> WithRawResponseTask&lt;CustomerQueryRecords&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a customer's record and details. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.GetCustomerAsync(4440);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">UpdateCustomerAsync</a>(customerId, CustomerData { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a customer record. Include only the fields you want to change.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.UpdateCustomerAsync(
    4440,
    new CustomerData
    {
        Firstname = "Irene",
        Lastname = "Canizales",
        Address1 = "145 Bishop's Trail",
        City = "Mountain City",
        State = "TN",
        Zip = "37612",
        Country = "US",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CustomerData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">DeleteCustomerAsync</a>(customerId) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a customer record.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.DeleteCustomerAsync(4440);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">RequestConsentAsync</a>(customerId) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends the consent opt-in email to the customer email address in the customer record.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.RequestConsentAsync(4440);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customer.<a href="/src/PayabliApi/Customer/CustomerClient.cs">LinkCustomerTransactionAsync</a>(customerId, transId) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Links a customer to a transaction by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customer.LinkCustomerTransactionAsync(4440, "45-as456777hhhhhhhhhh77777777-324");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## CheckCapture
<details><summary><code>client.CheckCapture.<a href="/src/PayabliApi/CheckCapture/CheckCaptureClient.cs">CheckProcessingAsync</a>(CheckCaptureRequestBody { ... }) -> WithRawResponseTask&lt;CheckCaptureResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Captures a check for Remote Deposit Capture (RDC) using the provided check images and details. This endpoint handles the OCR extraction of check data including MICR, routing number, account number, and amount. See the [RDC guide](/developers/developer-guides/pay-in-rdc) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CheckCapture.CheckProcessingAsync(
    new CheckCaptureRequestBody
    {
        EntryPoint = "8cfec329267",
        FrontImage = "/9j/4AAQSkZJRgABAQEASABIAAD...",
        RearImage = "/9j/4AAQSkZJRgABAQEASABIAAD...",
        CheckAmount = 12550,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CheckCaptureRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## MoneyIn
<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">AuthorizeAsync</a>(RequestPaymentAuthorize { ... }) -> WithRawResponseTask&lt;AuthResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. New integrations should use the [Authorize endpoint](/developers/api-reference/moneyinV2/authorize-a-transaction), then capture, void, or refund the resulting transaction with the corresponding endpoints. Transactions created with this legacy endpoint must be managed with the legacy lifecycle endpoints — they aren't interchangeable with the current ones.
</Warning>


Authorize a card transaction. This returns an authorization code and reserves funds for the merchant. Authorized transactions aren't flagged for settlement until [captured](/developers/api-reference/moneyin/capture-an-authorized-transaction).

Only card transactions can be authorized. This endpoint can't be used for ACH transactions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.AuthorizeAsync(
    new RequestPaymentAuthorize
    {
        Body = new TransRequestBody
        {
            PaymentDetails = new PaymentDetail { TotalAmount = 1.1 },
            PaymentMethod = new PayMethodCredit
            {
                Cardexp = "cardexp",
                Cardnumber = "cardnumber",
                Method = PayMethodCreditMethod.Card,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPaymentAuthorize` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">CaptureAsync</a>(transId, amount) -> WithRawResponseTask&lt;CaptureResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. Use [POST `/capture/{transId}`](/developers/api-reference/moneyin/capture-an-authorized-transaction) instead, which supports partial captures and service fee adjustments.
</Warning>

  Capture an [authorized
transaction](/developers/api-reference/moneyin/authorize-a-transaction) to complete the transaction and move funds from the customer to merchant account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.CaptureAsync("transId", 1.1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**amount:** `double` — Amount to be captured. The amount can't be greater the original total amount of the transaction. `0` captures the total amount authorized in the transaction. Partial captures aren't supported.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">CaptureAuthAsync</a>(transId, CaptureRequest { ... }) -> WithRawResponseTask&lt;CaptureResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. Use it only to capture transactions originally authorized with the legacy [Authorize endpoint](/developers/api-reference/moneyin/authorize-a-transaction). New integrations should use the [Capture endpoint](/developers/api-reference/moneyinV2/capture-an-authorized-transaction), which only works on transactions authorized with the current [Authorize endpoint](/developers/api-reference/moneyinV2/authorize-a-transaction).
</Warning>

Capture an [authorized transaction](/developers/api-reference/moneyin/authorize-a-transaction) to complete the transaction and move funds from the customer to merchant account.

You can use this endpoint to capture both full and partial amounts of the original authorized transaction. See [Capture an authorized transaction](/developers/developer-guides/pay-in-auth-and-capture) for more information about this endpoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.CaptureAuthAsync(
    "transId",
    new CaptureRequest { PaymentDetails = new CapturePaymentDetails { TotalAmount = 1.1 } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**request:** `CaptureRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">CreditAsync</a>(RequestCredit { ... }) -> WithRawResponseTask&lt;PayabliApiResponse0&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Make a temporary microdeposit in a customer account to verify the customer's ownership and access to the target account. Reverse the microdeposit with `reverseCredit`. Payabli doesn't automatically make microdeposits when you add a bank account, so you must make the requests yourself.

This feature must be enabled by Payabli on a per-merchant basis. Contact support for help.

Each merchant has an ACH credit limit, set in its ACH configuration. The limit defaults to `0`, so Payabli rejects ACH credits until the merchant's limit is set. The amount must also be within the merchant's minimum and maximum transaction amounts. ACH credits have no count limit of their own, but the general API rate limit and the account's risk rules still apply.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.CreditAsync(
    new RequestCredit
    {
        IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA",
        CustomerData = new PayorDataRequest
        {
            BillingAddress1 = "5127 Linkwood ave",
            CustomerNumber = "C-90010",
        },
        Entrypoint = "8cfec329267",
        PaymentDetails = new PaymentDetailCredit { ServiceFee = 0, TotalAmount = 1 },
        PaymentMethod = new RequestCreditPaymentMethod
        {
            AchAccount = "88354454",
            AchAccountType = Achaccounttype.Checking,
            AchHolder = "John Smith",
            AchRouting = "021000021",
            Method = RequestCreditPaymentMethodMethod.Ach,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestCredit` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">DetailsAsync</a>(transId) -> WithRawResponseTask&lt;TransactionQueryRecordsCustomer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a processed transaction's details. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.DetailsAsync("45-as456777hhhhhhhhhh77777777-324");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">GetpaidAsync</a>(RequestPayment { ... }) -> WithRawResponseTask&lt;PayabliApiResponseGetPaid&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. New integrations should use the [Make a transaction endpoint](/developers/api-reference/moneyinV2/make-a-transaction) and manage the resulting transaction with the corresponding void or refund endpoints. Transactions created with this legacy endpoint must be managed with the legacy lifecycle endpoints — they aren't interchangeable with the current ones.
</Warning>

Make a single transaction. This method authorizes and captures a payment in one step.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.GetpaidAsync(
    new RequestPayment
    {
        Body = new TransRequestBody
        {
            PaymentDetails = new PaymentDetail { TotalAmount = 1.1 },
            PaymentMethod = new PayMethodCredit
            {
                Cardexp = "cardexp",
                Cardnumber = "cardnumber",
                Method = PayMethodCreditMethod.Card,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPayment` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">ReverseAsync</a>(transId, amount) -> WithRawResponseTask&lt;ReverseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated and only works on transactions created with the legacy endpoints. There's no equivalent in the current endpoints. For transactions created with [Make a transaction](/developers/api-reference/moneyinV2/make-a-transaction) or [Authorize](/developers/api-reference/moneyinV2/authorize-a-transaction), check the transaction's settlement status and call [Void](/developers/api-reference/moneyinV2/void-a-transaction) or [Refund](/developers/api-reference/moneyinV2/refund-a-settled-transaction) based on the result.
</Warning>

A reversal either refunds or voids a transaction independent of the transaction's settlement status. Send a reversal request for a transaction, and Payabli automatically determines whether it's a refund or void. You don't need to know whether the transaction is settled or not. This endpoint only works on transactions made with the legacy endpoints. For transactions made with the current endpoints, check the transaction's settlement status and call void or refund based on the result.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.ReverseAsync("transId", 1.1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**amount:** `double` 

Amount to reverse from original transaction, minus any service fees charged on the original transaction.

The amount provided can't be greater than the original total amount of the transaction, minus service fees. For example, if a transaction was $90 plus a $10 service fee, you can reverse up to $90.

An amount equal to zero will refunds the total amount authorized minus any service fee.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">RefundAsync</a>(transId, amount) -> WithRawResponseTask&lt;RefundResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. Use it only to refund transactions originally created with the legacy endpoints. New integrations should use the [Refund endpoint](/developers/api-reference/moneyinV2/refund-a-settled-transaction), which only works on transactions created with [Make a transaction](/developers/api-reference/moneyinV2/make-a-transaction) or [Authorize](/developers/api-reference/moneyinV2/authorize-a-transaction).
</Warning>

Refund a transaction that has settled and send money back to the account holder. If a transaction hasn't been settled, void it instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.RefundAsync("transId", 1.1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**amount:** `double` 

Amount to refund from original transaction, minus any service fees charged on the original transaction.

The amount provided can't be greater than the original total amount of the transaction, minus service fees. For example, if a transaction was \$90 plus a \$10 service fee, you can refund up to \$90.

An amount equal to zero will refund the total amount authorized minus any service fee.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">RefundWithInstructionsAsync</a>(transId, RequestRefund { ... }) -> WithRawResponseTask&lt;RefundWithInstructionsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. Use it only to refund transactions originally created with the legacy endpoints. To refund a split-funded transaction created with [Make a transaction](/developers/api-reference/moneyinV2/make-a-transaction) or [Authorize](/developers/api-reference/moneyinV2/authorize-a-transaction), use the [Refund endpoint](/developers/api-reference/moneyinV2/refund-a-settled-transaction) with split instructions in the request body.
</Warning>

Refunds a settled transaction with split instructions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.RefundWithInstructionsAsync("transId", new RequestRefund());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**request:** `RequestRefund` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">ReverseCreditAsync</a>(transId) -> WithRawResponseTask&lt;PayabliApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Reverse microdeposits that are used to verify customer account ownership and access. The `transId` value is returned in the success response for the original credit transaction made with `api/MoneyIn/makecredit`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.ReverseCreditAsync("45-as456777hhhhhhhhhh77777777-324");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">SendReceipt2TransAsync</a>(transId, SendReceipt2TransRequest { ... }) -> WithRawResponseTask&lt;ReceiptResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Send a payment receipt for a transaction.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.SendReceipt2TransAsync(
    "45-as456777hhhhhhhhhh77777777-324",
    new SendReceipt2TransRequest { Email = "example@email.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**request:** `SendReceipt2TransRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">ValidateAsync</a>(RequestPaymentValidate { ... }) -> WithRawResponseTask&lt;ValidateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Validates a card number without running a transaction or authorizing a charge.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.ValidateAsync(
    new RequestPaymentValidate
    {
        IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA",
        EntryPoint = "8cfec329267",
        PaymentMethod = new RequestPaymentValidatePaymentMethod
        {
            Method = RequestPaymentValidatePaymentMethodMethod.Card,
            Cardnumber = "4360000001000005",
            Cardexp = "12/29",
            Cardzip = "14602-8328",
            CardHolder = "Dianne Becker-Smith",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPaymentValidate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">VoidAsync</a>(transId) -> WithRawResponseTask&lt;VoidResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. Use it only to void transactions originally created with the legacy endpoints. New integrations should use the [Void endpoint](/developers/api-reference/moneyinV2/void-a-transaction), which only works on transactions created with [Make a transaction](/developers/api-reference/moneyinV2/make-a-transaction) or [Authorize](/developers/api-reference/moneyinV2/authorize-a-transaction).
</Warning>

Cancel a transaction that hasn't been settled yet. Voiding non-captured authorizations prevents future captures. If a transaction has been settled, refund it instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.VoidAsync("transId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Getpaidv2Async</a>(RequestPaymentV2 { ... }) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Make a single transaction. This method authorizes and captures a payment in one step. This is the v2 version of the `api/MoneyIn/getpaid` endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Getpaidv2Async(
    new RequestPaymentV2
    {
        Body = new TransRequestBody
        {
            CustomerData = new PayorDataRequest { CustomerId = 4440 },
            EntryPoint = "8cfec329267",
            Ipaddress = "255.255.255.255",
            PaymentDetails = new PaymentDetail { ServiceFee = 0, TotalAmount = 100 },
            PaymentMethod = new PayMethodCredit
            {
                Cardcvv = "999",
                Cardexp = "02/27",
                CardHolder = "John Cassian",
                Cardnumber = "4111111111111111",
                Cardzip = "12345",
                Initiator = "payor",
                Method = PayMethodCreditMethod.Card,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPaymentV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Authorizev2Async</a>(RequestPaymentAuthorizeV2 { ... }) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Authorize a card transaction. This returns an authorization code and reserves funds for the merchant. Authorized transactions aren't flagged for settlement until captured. This is the v2 version of the `api/MoneyIn/authorize` endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.

**Note**: Only card transactions can be authorized. This endpoint can't be used for ACH transactions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Authorizev2Async(
    new RequestPaymentAuthorizeV2
    {
        Body = new TransRequestBody
        {
            CustomerData = new PayorDataRequest { CustomerId = 4440 },
            EntryPoint = "8cfec329267",
            Ipaddress = "255.255.255.255",
            PaymentDetails = new PaymentDetail { ServiceFee = 0, TotalAmount = 100 },
            PaymentMethod = new PayMethodCredit
            {
                Cardcvv = "999",
                Cardexp = "02/27",
                CardHolder = "John Cassian",
                Cardnumber = "4111111111111111",
                Cardzip = "12345",
                Initiator = "payor",
                Method = PayMethodCreditMethod.Card,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPaymentAuthorizeV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Capturev2Async</a>(transId, CaptureRequest { ... }) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Capture an authorized transaction to complete the transaction and move funds from the customer to merchant account. This is the v2 version of the `api/MoneyIn/capture/{transId}` endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Capturev2Async(
    "10-7d9cd67d-2d5d-4cd7-a1b7-72b8b201ec13",
    new CaptureRequest
    {
        PaymentDetails = new CapturePaymentDetails { TotalAmount = 105, ServiceFee = 5 },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**request:** `CaptureRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Refundv2Async</a>(transId, RefundV2Request? { ... }) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Give a full refund for a transaction that has settled and send money back to the account holder. To perform a partial refund, see [Partially refund a transaction](/developers/api-reference/moneyinV2/partial-refund-a-settled-transaction).

This is the v2 version of the refund endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.

<Note>
  To refund a split-funded transaction, include split instructions in the request body. Omit the body for a standard refund.
</Note>
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Refundv2Async("10-3ffa27df-b171-44e0-b251-e95fbfc7a723");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**request:** `RefundV2Request?` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Refundv2AmountAsync</a>(transId, amount, RefundV2Request? { ... }) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Refund a transaction that has settled and send money back to the account holder. If `amount` is set to 0, performs a full refund. When a non-zero `amount` is provided, this endpoint performs a partial refund.

This is the v2 version of the refund endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.

<Note>
  For a standard refund, whether full (`amount` set to 0) or partial, send no request body. Include a request body only to refund a split-funded transaction, with split instructions in `refundDetails`.
</Note>
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Refundv2AmountAsync("10-3ffa27df-b171-44e0-b251-e95fbfc7a723", 0);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>

<dl>
<dd>

**amount:** `double` — Amount to refund from original transaction, minus any service fees charged on the original transaction. If set to 0, performs a full refund.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RefundV2Request?` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyIn.<a href="/src/PayabliApi/MoneyIn/MoneyInClient.cs">Voidv2Async</a>(transId) -> WithRawResponseTask&lt;V2TransactionResponseWrapper&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancel a transaction that hasn't been settled yet. Voiding non-captured authorizations prevents future captures. This is the v2 version of the `api/MoneyIn/void/{transId}` endpoint, and returns the unified response format. See [Pay In unified response codes reference](/guides/pay-in-unified-response-codes-reference) for more information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyIn.Voidv2Async("10-3ffa27df-b171-44e0-b251-e95fbfc7a723");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Token
<details><summary><code>client.Token.<a href="/src/PayabliApi/Token/TokenClient.cs">CreateServerSideTokenAsync</a>(CreateServerSideTokenRequest { ... }) -> WithRawResponseTask&lt;PayabliAccessTokenResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Exchanges a client ID and client secret for a short-lived Bearer access token using the OAuth2 client-credentials flow. Designed for server-to-server use: the credentials and the returned token stay on your backend. Send the returned `access_token` in the `Authorization` header as `Bearer <access_token>` on subsequent API calls. See the [OAuth authentication guide](/developers/oauth-authentication) for the full flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Token.CreateServerSideTokenAsync(
    new CreateServerSideTokenRequest
    {
        ClientId = "YOUR_CLIENT_ID",
        ClientSecret = "YOUR_CLIENT_SECRET",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateServerSideTokenRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Session
<details><summary><code>client.Session.<a href="/src/PayabliApi/Session/SessionClient.cs">InitSessionAsync</a>(entry, InitSessionRequest { ... }) -> WithRawResponseTask&lt;SessionInitResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Initializes an embedded component session with the specified
configuration. Call it from your server right before you show the
component, then send the response's `data` object to your page
unchanged and pass it to the components SDK. See the
[Embedded components overview](/guides/embedded-components-overview)
for the full architecture.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Session.InitSessionAsync(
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
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` 

The entry name of the organization or paypoint that your API
credentials belong to. This can differ from `entryPoint` in the
request body, which identifies the paypoint that processes the
payment.
    
</dd>
</dl>

<dl>
<dd>

**request:** `InitSessionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscription
<details><summary><code>client.Subscription.<a href="/src/PayabliApi/Subscription/SubscriptionClient.cs">GetSubscriptionAsync</a>(subId) -> WithRawResponseTask&lt;SubscriptionQueryRecords&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a single subscription's details. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscription.GetSubscriptionAsync(231);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**subId:** `int` — The subscription ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscription.<a href="/src/PayabliApi/Subscription/SubscriptionClient.cs">UpdateSubscriptionAsync</a>(subId, RequestUpdateSchedule { ... }) -> WithRawResponseTask&lt;UpdateSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a subscription's details.

Any update that doesn't send `setPause: true` resumes a paused subscription. When you resume a subscription without `scheduleDetails` and its `NextDate` is today or earlier, Payabli moves `NextDate` forward by whole cycles until it's after today (UTC), and doesn't charge the skipped cycles. See [Resume a subscription](/guides/pay-in-developer-subscriptions-manage#resume-a-subscription) for details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscription.UpdateSubscriptionAsync(
    231,
    new RequestUpdateSchedule { SetPause = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**subId:** `int` — The subscription ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RequestUpdateSchedule` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscription.<a href="/src/PayabliApi/Subscription/SubscriptionClient.cs">RemoveSubscriptionAsync</a>(subId) -> WithRawResponseTask&lt;RemoveSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a subscription, autopay, or recurring payment and prevents future charges.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscription.RemoveSubscriptionAsync(231);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**subId:** `int` — The subscription ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscription.<a href="/src/PayabliApi/Subscription/SubscriptionClient.cs">NewSubscriptionAsync</a>(RequestSchedule { ... }) -> WithRawResponseTask&lt;AddSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a subscription or scheduled payment to run at a specified time and frequency. You can use stored payment method tokens for card, ACH, and digital wallets by passing them into the `paymentMethod.storedMethodId` field.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscription.NewSubscriptionAsync(
    new RequestSchedule
    {
        CustomerData = new PayorDataRequest { CustomerId = 4440 },
        EntryPoint = "8cfec329267",
        PaymentDetails = new PaymentDetail { ServiceFee = 0, TotalAmount = 100 },
        PaymentMethod = new PayMethodCredit
        {
            Cardcvv = "123",
            Cardexp = "12/29",
            CardHolder = "John Cassian",
            Cardnumber = "4111111111111111",
            Cardzip = "37615",
            Initiator = "payor",
            Method = PayMethodCreditMethod.Card,
        },
        ScheduleDetails = new ScheduleDetail
        {
            EndDate = "2027-12-31",
            Frequency = Frequency.Weekly,
            PlanId = 1,
            StartDate = "2027-01-01",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestSchedule` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Invoice
<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">AddInvoiceAsync</a>(entry, AddInvoiceRequest { ... }) -> WithRawResponseTask&lt;InvoiceResponseWithoutData&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates an invoice in an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.AddInvoiceAsync(
    "8cfec329267",
    new AddInvoiceRequest
    {
        Body = new InvoiceDataRequest
        {
            CustomerData = new PayorDataRequest
            {
                FirstName = "Tamara",
                LastName = "Bagratoni",
                CustomerNumber = "C-90010",
            },
            InvoiceData = new BillData
            {
                Items = new List<BillItem>()
                {
                    new BillItem
                    {
                        ItemProductName = "Adventure Consult",
                        ItemDescription = "Consultation for Georgian tours",
                        ItemCost = 100,
                        ItemQty = 2,
                        ItemMode = 2,
                        ItemTotalAmount = 200,
                    },
                    new BillItem
                    {
                        ItemProductName = "Deposit ",
                        ItemDescription = "Deposit for trip planning",
                        ItemCost = 882.37,
                        ItemQty = 1,
                        ItemMode = 2,
                        ItemTotalAmount = 882.37,
                    },
                },
                InvoiceDate = new DateOnly(2025, 10, 19),
                InvoiceType = 0,
                InvoiceStatus = 1,
                Frequency = Frequency.OneTime,
                InvoiceAmount = 1082.37,
                Discount = 10,
                InvoiceNumber = "INV-2345",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">GetAttachedFileFromInvoiceAsync</a>(idInvoice, filename, GetAttachedFileFromInvoiceRequest { ... }) -> WithRawResponseTask&lt;FileContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a file attached to an invoice. A public API token or a temporary token gets HTTP `403 Forbidden` with no file. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.GetAttachedFileFromInvoiceAsync(
    1,
    "filename",
    new GetAttachedFileFromInvoiceRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>

<dl>
<dd>

**filename:** `string` 

The filename in Payabli. Get this from the `zipName` field
in the `DocumentsRef.filelist` array returned by
`/api/Invoice/{idInvoice}`. Example: `0_Bill.pdf`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetAttachedFileFromInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">DeleteAttachedFromInvoiceAsync</a>(idInvoice, filename) -> WithRawResponseTask&lt;InvoiceResponseWithoutData&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a file attached to an invoice.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.DeleteAttachedFromInvoiceAsync(23548884, "0_Bill.pdf");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>

<dl>
<dd>

**filename:** `string` 

The filename in Payabli. Get this from the `zipName` field
in the `DocumentsRef.filelist` array returned by
`/api/Invoice/{idInvoice}`. Example: `0_Bill.pdf`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">GetInvoiceAsync</a>(idInvoice) -> WithRawResponseTask&lt;GetInvoiceRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a single invoice by ID. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.GetInvoiceAsync(23548884);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">EditInvoiceAsync</a>(idInvoice, EditInvoiceRequest { ... }) -> WithRawResponseTask&lt;InvoiceResponseWithoutData&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates details for a single invoice in an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.EditInvoiceAsync(
    23548884,
    new EditInvoiceRequest
    {
        Body = new InvoiceDataRequest
        {
            InvoiceData = new BillData
            {
                Items = new List<BillItem>()
                {
                    new BillItem
                    {
                        ItemProductName = "Deposit",
                        ItemDescription = "Deposit for trip planning",
                        ItemCost = 882.37,
                        ItemQty = 1,
                    },
                },
                InvoiceDate = new DateOnly(2025, 10, 19),
                InvoiceAmount = 982.37,
                InvoiceNumber = "INV-2345",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `EditInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">DeleteInvoiceAsync</a>(idInvoice) -> WithRawResponseTask&lt;InvoiceResponseWithoutData&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a single invoice from an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.DeleteInvoiceAsync(23548884);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">GetInvoiceNumberAsync</a>(entry) -> WithRawResponseTask&lt;InvoiceNumberResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the next available invoice number for a paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.GetInvoiceNumberAsync("8cfec329267");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">ListInvoicesAsync</a>(entry, ListInvoicesRequest { ... }) -> WithRawResponseTask&lt;QueryInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of invoices for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.ListInvoicesAsync(
    "8cfec329267",
    new ListInvoicesRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">ListInvoicesOrgAsync</a>(orgId, ListInvoicesOrgRequest { ... }) -> WithRawResponseTask&lt;QueryInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of invoices for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.ListInvoicesOrgAsync(
    900123,
    new ListInvoicesOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListInvoicesOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">SendInvoiceAsync</a>(idInvoice, SendInvoiceRequest { ... }) -> WithRawResponseTask&lt;SendInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends an invoice from an entrypoint via email.

Requires a token with the `invoices_update` permission. A token
without it gets `403 Forbidden` with an empty response body.

An invoice can be sent up to 5 times in 24 hours, counted from the
first send. Only sends that go out count toward the limit. Further
sends return `429 Too Many Requests` until the 24-hour window ends.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.SendInvoiceAsync(
    23548884,
    new SendInvoiceRequest { Attachfile = true, Mail2 = "tamara@example.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `SendInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoice.<a href="/src/PayabliApi/Invoice/InvoiceClient.cs">GetInvoicePdfAsync</a>(idInvoice) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Export a single invoice in PDF format.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoice.GetInvoicePdfAsync(23548884);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PaymentLink
<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">AddPayLinkFromInvoiceAsync</a>(idInvoice, PayLinkDataInvoice { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a payment link for an invoice from the invoice ID.

The payment page configuration blocks (`logo`, `page`, `paymentMethods`, `review`, `messageBeforePaying`, `paymentButton`, `notes`, `contactUs`, and `settings`) are optional. When you omit a block, Payabli applies a default rather than hiding it. The block is enabled at a fixed display order, so the generated page stays complete and branded. To hide a section, send the block explicitly with `enabled` set to `false`. An explicit value is always honored and is never replaced by a default. For each block's default, see its description in the request body.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.AddPayLinkFromInvoiceAsync(
    23548884,
    new PayLinkDataInvoice
    {
        Mail2 = "jo@example.com; ceo@example.com",
        ContactUs = new ContactElement
        {
            EmailLabel = "Email",
            Enabled = true,
            Header = "Contact Us",
            Order = 0,
            PaymentIcons = true,
            PhoneLabel = "Phone",
        },
        Invoices = new InvoiceElement
        {
            Enabled = true,
            InvoiceLink = new LabelElement
            {
                Enabled = true,
                Label = "View Invoice",
                Order = 0,
            },
            Order = 0,
            ViewInvoiceDetails = new LabelElement
            {
                Enabled = true,
                Label = "Invoice Details",
                Order = 0,
            },
        },
        Logo = new Element { Enabled = true, Order = 0 },
        MessageBeforePaying = new LabelElement
        {
            Enabled = true,
            Label = "Please review your payment details",
            Order = 0,
        },
        Notes = new NoteElement
        {
            Enabled = true,
            Header = "Additional Notes",
            Order = 0,
            Placeholder = "Enter any additional notes here",
            Value = "",
        },
        Page = new PageElement
        {
            Description = "Complete your payment securely",
            Enabled = true,
            Header = "Payment Page",
            Order = 0,
        },
        PaymentButton = new LabelElement
        {
            Enabled = true,
            Label = "Pay Now",
            Order = 0,
        },
        PaymentMethods = new MethodElement
        {
            AllMethodsChecked = true,
            Enabled = true,
            Header = "Payment Methods",
            Methods = new MethodsList
            {
                Amex = true,
                ApplePay = true,
                Discover = true,
                ECheck = true,
                Mastercard = true,
                Visa = true,
            },
            Order = 0,
            Settings = new MethodElementSettings
            {
                ApplePay = new MethodElementSettingsApplePay
                {
                    ButtonStyle = MethodElementSettingsApplePayButtonStyle.Black,
                    ButtonType = MethodElementSettingsApplePayButtonType.Pay,
                    Language = MethodElementSettingsApplePayLanguage.EnUs,
                },
            },
        },
        Payor = new PayorElement
        {
            Enabled = true,
            Fields = new List<PayorFields>()
            {
                new PayorFields
                {
                    Display = true,
                    Fixed = true,
                    Identifier = true,
                    Label = "Full Name",
                    Name = "fullName",
                    Order = 0,
                    Required = true,
                    Validation = "alpha",
                    Value = "",
                    Width = 0,
                },
            },
            Header = "Payor Information",
            Order = 0,
        },
        Review = new HeaderElement
        {
            Enabled = true,
            Header = "Review Payment",
            Order = 0,
        },
        Settings = new PagelinkSetting
        {
            Color = "#000000",
            CustomCssUrl = "https://example.com/custom.css",
            Language = "en",
            PageLogo = new FileContent
            {
                FContent =
                    "PHN2ZyB2aWV3Qm94PSIwIDAgODAwIDEwMDAiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+CiAgPCEtLSBCYWNrZ3JvdW5kIC0tPgogIDxyZWN0IHdpZHRoPSI4MDAiIGhlaWdodD0iMTAwMCIgZmlsbD0id2hpdGUiLz4KICAKICA8IS0tIENvbXBhbnkgSGVhZGVyIC0tPgogIDx0ZXh0IHg9IjQwIiB5PSI2MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjI0IiBmb250LXdlaWdodD0iYm9sZCIgZmlsbD0iIzJjM2U1MCI+R3J1enlhIEFkdmVudHVyZSBPdXRmaXR0ZXJzPC90ZXh0PgogIDxsaW5lIHgxPSI0MCIgeTE9IjgwIiB4Mj0iNzYwIiB5Mj0iODAiIHN0cm9rZT0iIzJjM2U1MCIgc3Ryb2tlLXdpZHRoPSIyIi8+CiAgCiAgPCEtLSBDb21wYW55IERldGFpbHMgLS0+CiAgPHRleHQgeD0iNDAiIHk9IjExMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj4xMjMgTW91bnRhaW4gVmlldyBSb2FkPC90ZXh0PgogIDx0ZXh0IHg9IjQwIiB5PSIxMzAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+VGJpbGlzaSwgR2VvcmdpYSAwMTA1PC90ZXh0PgogIDx0ZXh0IHg9IjQwIiB5PSIxNTAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+VGVsOiArOTk1IDMyIDEyMyA0NTY3PC90ZXh0PgogIDx0ZXh0IHg9IjQwIiB5PSIxNzAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+RW1haWw6IGluZm9AZ3J1enlhYWR2ZW50dXJlcy5jb208L3RleHQ+CgogIDwhLS0gSW52b2ljZSBUaXRsZSAtLT4KICA8dGV4dCB4PSI2MDAiIHk9IjExMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjI0IiBmb250LXdlaWdodD0iYm9sZCIgZmlsbD0iIzJjM2U1MCI+SU5WT0lDRTwvdGV4dD4KICA8dGV4dCB4PSI2MDAiIHk9IjE0MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj5EYXRlOiAxMi8xMS8yMDI0PC90ZXh0PgogIDx0ZXh0IHg9IjYwMCIgeT0iMTYwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPkludm9pY2UgIzogR1JaLTIwMjQtMTEyMzwvdGV4dD4KCiAgPCEtLSBCaWxsIFRvIFNlY3Rpb24gLS0+CiAgPHRleHQgeD0iNDAiIHk9IjIyMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE2IiBmb250LXdlaWdodD0iYm9sZCIgZmlsbD0iIzJjM2U1MCI+QklMTCBUTzo8L3RleHQ+CiAgPHJlY3QgeD0iNDAiIHk9IjIzNSIgd2lkdGg9IjMwMCIgaGVpZ2h0PSI4MCIgZmlsbD0iI2Y3ZjlmYSIvPgogIDx0ZXh0IHg9IjUwIiB5PSIyNjAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+W0N1c3RvbWVyIE5hbWVdPC90ZXh0PgogIDx0ZXh0IHg9IjUwIiB5PSIyODAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+W0FkZHJlc3MgTGluZSAxXTwvdGV4dD4KICA8dGV4dCB4PSI1MCIgeT0iMzAwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPltDaXR5LCBDb3VudHJ5XTwvdGV4dD4KCiAgPCEtLSBUYWJsZSBIZWFkZXJzIC0tPgogIDxyZWN0IHg9IjQwIiB5PSIzNDAiIHdpZHRoPSI3MjAiIGhlaWdodD0iMzAiIGZpbGw9IiMyYzNlNTAiLz4KICA8dGV4dCB4PSI1MCIgeT0iMzYwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZvbnQtd2VpZ2h0PSJib2xkIiBmaWxsPSJ3aGl0ZSI+RGVzY3JpcHRpb248L3RleHQ+CiAgPHRleHQgeD0iNDUwIiB5PSIzNjAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IndoaXRlIj5RdWFudGl0eTwvdGV4dD4KICA8dGV4dCB4PSI1NTAiIHk9IjM2MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmb250LXdlaWdodD0iYm9sZCIgZmlsbD0id2hpdGUiPlJhdGU8L3RleHQ+CiAgPHRleHQgeD0iNjgwIiB5PSIzNjAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IndoaXRlIj5BbW91bnQ8L3RleHQ+CgogIDwhLS0gVGFibGUgUm93cyAtLT4KICA8cmVjdCB4PSI0MCIgeT0iMzcwIiB3aWR0aD0iNzIwIiBoZWlnaHQ9IjMwIiBmaWxsPSIjZjdmOWZhIi8+CiAgPHRleHQgeD0iNTAiIHk9IjM5MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj5Nb3VudGFpbiBDbGltYmluZyBFcXVpcG1lbnQgUmVudGFsPC90ZXh0PgogIDx0ZXh0IHg9IjQ1MCIgeT0iMzkwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPjE8L3RleHQ+CiAgPHRleHQgeD0iNTUwIiB5PSIzOTAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+JDI1MC4wMDwvdGV4dD4KICA8dGV4dCB4PSI2ODAiIHk9IjM5MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj4kMjUwLjAwPC90ZXh0PgoKICA8cmVjdCB4PSI0MCIgeT0iNDAwIiB3aWR0aD0iNzIwIiBoZWlnaHQ9IjMwIiBmaWxsPSJ3aGl0ZSIvPgogIDx0ZXh0IHg9IjUwIiB5PSI0MjAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+R3VpZGVkIFRyZWsgUGFja2FnZSAtIDIgRGF5czwvdGV4dD4KICA8dGV4dCB4PSI0NTAiIHk9IjQyMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj4xPC90ZXh0PgogIDx0ZXh0IHg9IjU1MCIgeT0iNDIwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPiQ0MDAuMDA8L3RleHQ+CiAgPHRleHQgeD0iNjgwIiB5PSI0MjAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+JDQwMC4wMDwvdGV4dD4KCiAgPHJlY3QgeD0iNDAiIHk9IjQzMCIgd2lkdGg9IjcyMCIgaGVpZ2h0PSIzMCIgZmlsbD0iI2Y3ZjlmYSIvPgogIDx0ZXh0IHg9IjUwIiB5PSI0NTAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+U2FmZXR5IEVxdWlwbWVudCBQYWNrYWdlPC90ZXh0PgogIDx0ZXh0IHg9IjQ1MCIgeT0iNDUwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPjE8L3RleHQ+CiAgPHRleHQgeD0iNTUwIiB5PSI0NTAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+JDE1MC4wMDwvdGV4dD4KICA8dGV4dCB4PSI2ODAiIHk9IjQ1MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj4kMTUwLjAwPC90ZXh0PgoKICA8IS0tIFRvdGFscyAtLT4KICA8bGluZSB4MT0iNDAiIHkxPSI0ODAiIHgyPSI3NjAiIHkyPSI0ODAiIHN0cm9rZT0iIzJjM2U1MCIgc3Ryb2tlLXdpZHRoPSIxIi8+CiAgPHRleHQgeD0iNTUwIiB5PSI1MTAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IiMzNDQ5NWUiPlN1YnRvdGFsOjwvdGV4dD4KICA8dGV4dCB4PSI2ODAiIHk9IjUxMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj4kODAwLjAwPC90ZXh0PgogIDx0ZXh0IHg9IjU1MCIgeT0iNTM1IiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZvbnQtd2VpZ2h0PSJib2xkIiBmaWxsPSIjMzQ0OTVlIj5UYXggKDE4JSk6PC90ZXh0PgogIDx0ZXh0IHg9IjY4MCIgeT0iNTM1IiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPiQxNDQuMDA8L3RleHQ+CiAgPHRleHQgeD0iNTUwIiB5PSI1NzAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNiIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IiMyYzNlNTAiPlRvdGFsOjwvdGV4dD4KICA8dGV4dCB4PSI2ODAiIHk9IjU3MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE2IiBmb250LXdlaWdodD0iYm9sZCIgZmlsbD0iIzJjM2U1MCI+JDk0NC4wMDwvdGV4dD4KCiAgPCEtLSBQYXltZW50IFRlcm1zIC0tPgogIDx0ZXh0IHg9IjQwIiB5PSI2NDAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNiIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IiMyYzNlNTAiPlBheW1lbnQgVGVybXM8L3RleHQ+CiAgPHRleHQgeD0iNDAiIHk9IjY3MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjMzQ0OTVlIj5QYXltZW50IGlzIGR1ZSB3aXRoaW4gMzAgZGF5czwvdGV4dD4KICA8dGV4dCB4PSI0MCIgeT0iNjkwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPlBsZWFzZSBpbmNsdWRlIGludm9pY2UgbnVtYmVyIG9uIHBheW1lbnQ8L3RleHQ+CgogIDwhLS0gQmFuayBEZXRhaWxzIC0tPgogIDx0ZXh0IHg9IjQwIiB5PSI3MzAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNiIgZm9udC13ZWlnaHQ9ImJvbGQiIGZpbGw9IiMyYzNlNTAiPkJhbmsgRGV0YWlsczwvdGV4dD4KICA8dGV4dCB4PSI0MCIgeT0iNzYwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPkJhbms6IEJhbmsgb2YgR2VvcmdpYTwvdGV4dD4KICA8dGV4dCB4PSI0MCIgeT0iNzgwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiMzNDQ5NWUiPklCQU46IEdFMTIzNDU2Nzg5MDEyMzQ1Njc4PC90ZXh0PgogIDx0ZXh0IHg9IjQwIiB5PSI4MDAiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzM0NDk1ZSI+U1dJRlQ6IEJBR0FHRTIyPC90ZXh0PgoKICA8IS0tIEZvb3RlciAtLT4KICA8bGluZSB4MT0iNDAiIHkxPSI5MDAiIHgyPSI3NjAiIHkyPSI5MDAiIHN0cm9rZT0iIzJjM2U1MCIgc3Ryb2tlLXdpZHRoPSIxIi8+CiAgPHRleHQgeD0iNDAiIHk9IjkzMCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjEyIiBmaWxsPSIjN2Y4YzhkIj5UaGFuayB5b3UgZm9yIGNob29zaW5nIEdydXp5YSBBZHZlbnR1cmUgT3V0Zml0dGVyczwvdGV4dD4KICA8dGV4dCB4PSI0MCIgeT0iOTUwIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTIiIGZpbGw9IiM3ZjhjOGQiPnd3dy5ncnV6eWFhZHZlbnR1cmVzLmNvbTwvdGV4dD4KPC9zdmc+Cg==",
                Filename = "logo.jpg",
                Ftype = FileContentFtype.Jpg,
                Furl = "",
            },
            RedirectAfterApprove = true,
            RedirectAfterApproveUrl = "https://example.com/success",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idInvoice:** `int` — Invoice ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayLinkDataInvoice` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">AddPayLinkFromBillAsync</a>(billId, PayLinkDataBill { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a payment link for a bill from the bill ID. The vendor receives a secure page where they can select their preferred payment method (ACH, virtual card, or check) and complete the payment.

You can't generate a payment link for a recurring bill (`mode` is `1`), because its autopay pays it. The request returns `400`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.AddPayLinkFromBillAsync(
    54323,
    new PayLinkDataBill
    {
        Mail2 = "jo@example.com; ceo@example.com",
        Body = new PaymentPageRequestBodyOut
        {
            ContactUs = new ContactElement
            {
                EmailLabel = "Email",
                Enabled = true,
                Header = "Contact Us",
                Order = 0,
                PaymentIcons = true,
                PhoneLabel = "Phone",
            },
            Logo = new Element { Enabled = true, Order = 0 },
            MessageBeforePaying = new LabelElement
            {
                Enabled = true,
                Label = "Please review your payment details",
                Order = 0,
            },
            Notes = new NoteElement
            {
                Enabled = true,
                Header = "Additional Notes",
                Order = 0,
                Placeholder = "Enter any additional notes here",
                Value = "",
            },
            Page = new PageElement
            {
                Description = "Get paid securely",
                Enabled = true,
                Header = "Payment Page",
                Order = 0,
            },
            PaymentButton = new LabelElement
            {
                Enabled = true,
                Label = "Pay Now",
                Order = 0,
            },
            PaymentMethods = new MethodElementOut
            {
                AllMethodsChecked = true,
                AllowMultipleMethods = true,
                DefaultMethod = "vcard",
                Enabled = true,
                Header = "Payment Methods",
                Methods = new MethodsListOut
                {
                    Ach = true,
                    Check = true,
                    Vcard = true,
                },
                Order = 0,
                ShowPreviewVirtualCard = true,
            },
            Review = new HeaderElement
            {
                Enabled = true,
                Header = "Review Payment",
                Order = 0,
            },
            Settings = new PagelinkSetting { Color = "#000000", Language = "en" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billId:** `int` — The Payabli ID for the bill.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayLinkDataBill` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">DeletePayLinkFromIdAsync</a>(payLinkId) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a payment link by ID. Deleting is permanent.

For a vendor payment link, deleting it also removes the link from its
bill, if the bill is still active or approved, so you can create a new
payment link for that bill. Sending `status: Deleted` to
`PATCH /PaymentLink/out/{paylinkId}` does the same thing. To stop a
vendor payment link but keep it on the bill, cancel it instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.DeletePayLinkFromIdAsync("2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payLinkId:** `string` — ID for the payment link.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">GetPayLinkFromIdAsync</a>(paylinkId) -> WithRawResponseTask&lt;GetPayLinkFromIdResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a payment link by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.GetPayLinkFromIdAsync("2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paylinkId:** `string` — ID for payment link
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">PushPayLinkFromIdAsync</a>(payLinkId, PushPayLinkRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Send a payment link to the specified email addresses or phone numbers.

Requires a token with the `paymentlink_create` or
`vendorpaymentlink_create` permission. A token without either one,
including a public token or a payment link temporary token, gets
`403 Forbidden` with an empty response body.

A payment link can be sent up to 5 times in 24 hours, counted from
the first send. Sends through the send and push endpoints share this
limit, and only sends that go out count toward it. Further sends
return `429 Too Many Requests` until the 24-hour window ends.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.PushPayLinkFromIdAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new PushPayLinkRequest(new PushPayLinkRequest.Sms(new PushPayLinkRequestSms()))
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payLinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PushPayLinkRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">RefreshPayLinkFromIdAsync</a>(payLinkId, RefreshPayLinkFromIdRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Refresh a payment link's content after an update.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.RefreshPayLinkFromIdAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new RefreshPayLinkFromIdRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payLinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RefreshPayLinkFromIdRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">SendPayLinkFromIdAsync</a>(payLinkId, SendPayLinkFromIdRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a payment link to the specified email addresses.

Requires a token with the `paymentlink_create` or
`vendorpaymentlink_create` permission. A token without either one,
including a public token or a payment link temporary token, gets
`403 Forbidden` with an empty response body.

A payment link can be sent up to 5 times in 24 hours, counted from
the first send. Sends through the send and push endpoints share this
limit, and only sends that go out count toward it. Further sends
return `429 Too Many Requests` until the 24-hour window ends.

For a vendor payment link:

- Payabli doesn't resend a link automatically. The link is emailed
  only when you create it with `mail2` or call this endpoint.
  `POST /PaymentLink/push/{payLinkId}` doesn't accept vendor payment
  links.
- You can't send an expired link. The request fails with `Payment
  link is expired`. Reactivate the link with a new `expirationDate`
  through `PATCH /PaymentLink/out/{paylinkId}`, then send it.
- If the link has no expiration date, sending it sets the link to
  expire 30 days after the send. Sending
  doesn't change an expiration date that's still in the future.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.SendPayLinkFromIdAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new SendPayLinkFromIdRequest { Mail2 = "jo@example.com; ceo@example.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payLinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SendPayLinkFromIdRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">UpdatePayLinkFromIdAsync</a>(payLinkId, PayLinkUpdateData { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a payment link's details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.UpdatePayLinkFromIdAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new PayLinkUpdateData
    {
        Notes = new NoteElement
        {
            Enabled = true,
            Header = "Additional Notes",
            Order = 0,
            Placeholder = "Enter any additional notes here",
            Value = "",
        },
        PaymentButton = new LabelElement
        {
            Enabled = true,
            Label = "Pay Now",
            Order = 0,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payLinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayLinkUpdateData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">AddPayLinkFromBillLotNumberAsync</a>(lotNumber, PayLinkDataOut { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a vendor payment link for a specific bill lot number. This allows you to pay all bills with the same lot number for a vendor with a single payment link.

The link leaves out recurring bills (`mode` is `1`), because their autopays pay them.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.AddPayLinkFromBillLotNumberAsync(
    "LOT-2024-001",
    new PayLinkDataOut
    {
        EntryPoint = "8cfec329267",
        VendorNumber = "VEN-123",
        Mail2 = "customer@example.com; billing@example.com",
        AmountFixed = "true",
        Body = new PaymentPageRequestBodyOut
        {
            ContactUs = new ContactElement
            {
                EmailLabel = "Email",
                Enabled = true,
                Header = "Contact Us",
                Order = 0,
                PaymentIcons = true,
                PhoneLabel = "Phone",
            },
            Logo = new Element { Enabled = true, Order = 0 },
            MessageBeforePaying = new LabelElement
            {
                Enabled = true,
                Label = "Please review your payment details",
                Order = 0,
            },
            Notes = new NoteElement
            {
                Enabled = true,
                Header = "Additional Notes",
                Order = 0,
                Placeholder = "Enter any additional notes here",
                Value = "",
            },
            Page = new PageElement
            {
                Description = "Get paid securely",
                Enabled = true,
                Header = "Payment Page",
                Order = 0,
            },
            PaymentButton = new LabelElement
            {
                Enabled = true,
                Label = "Pay Now",
                Order = 0,
            },
            PaymentMethods = new MethodElementOut
            {
                AllMethodsChecked = true,
                AllowMultipleMethods = true,
                DefaultMethod = "vcard",
                Enabled = true,
                Header = "Payment Methods",
                Methods = new MethodsListOut
                {
                    Ach = true,
                    Check = true,
                    Vcard = true,
                },
                Order = 0,
                ShowPreviewVirtualCard = true,
            },
            Review = new HeaderElement
            {
                Enabled = true,
                Header = "Review Payment",
                Order = 0,
            },
            Settings = new PagelinkSetting { Color = "#000000", Language = "en" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**lotNumber:** `string` — Lot number of the bills to pay. All bills with this lot number will be included.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayLinkDataOut` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">AddPayLinkFromBillsAsync</a>(PayLinkDataMultipleBills { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates one vendor payment link that pays 2 to 50 bills from the
same vendor in one paypoint. The link amount is the sum of the bills'
net amounts, and the vendor page lists the bills by due date.

Every bill must be Active or Approved, have a net amount above 0, and
not already be covered by another active vendor link. Recurring bills
can't be part of a vendor link, and the vendor must be active. A bill
whose earlier vendor link has the Expired status can be included.

The request stops at the first rule a bill fails and returns HTTP
`400`. Fewer than 2 or more than 50 distinct bill IDs, a recurring
bill, and bills from different vendors return response code `0`. A
bill that doesn't exist in the paypoint or isn't Active or Approved
returns `3410`, an inactive vendor returns `3409`, and a bill already
on another active link returns `3413`. The reason is in
`responseData.explanation`.

Payabli checks the bills again each time the link is opened or sent.
If a bill was deleted or changed its status, amount, or vendor, moved
to another vendor link, or became a recurring bill, both fail with
response code `3411`. Undoing the change makes the link work again.
Otherwise, delete the link and generate a new one.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.AddPayLinkFromBillsAsync(
    new PayLinkDataMultipleBills
    {
        EntryPoint = "8cfec329267",
        BillIds = new List<int>() { 54323, 54324 },
        Mail2 = "jo@example.com",
        Body = new PaymentPageRequestBodyOut
        {
            ContactUs = new ContactElement
            {
                EmailLabel = "Email",
                Enabled = true,
                Header = "Contact Us",
                Order = 0,
                PaymentIcons = true,
                PhoneLabel = "Phone",
            },
            Logo = new Element { Enabled = true, Order = 0 },
            MessageBeforePaying = new LabelElement
            {
                Enabled = true,
                Label = "Please review your payment details",
                Order = 0,
            },
            Notes = new NoteElement
            {
                Enabled = true,
                Header = "Additional Notes",
                Order = 0,
                Placeholder = "Enter any additional notes here",
                Value = "",
            },
            Page = new PageElement
            {
                Description = "Get paid securely",
                Enabled = true,
                Header = "Payment Page",
                Order = 0,
            },
            PaymentButton = new LabelElement
            {
                Enabled = true,
                Label = "Pay Now",
                Order = 0,
            },
            PaymentMethods = new MethodElementOut
            {
                AllMethodsChecked = true,
                AllowMultipleMethods = true,
                DefaultMethod = "vcard",
                Enabled = true,
                Header = "Payment Methods",
                Methods = new MethodsListOut
                {
                    Ach = true,
                    Check = true,
                    Vcard = true,
                },
                Order = 0,
                ShowPreviewVirtualCard = true,
            },
            Review = new HeaderElement
            {
                Enabled = true,
                Header = "Review Payment",
                Order = 0,
            },
            Settings = new PagelinkSetting { Color = "#000000", Language = "en" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayLinkDataMultipleBills` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">PatchOutPaymentLinkAsync</a>(paylinkId, PatchOutPaymentLinkRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially updates one or more of a Pay Out payment link's content, expiration date, or status. Use this to modify the payment page configuration, extend or change the expiration, or cancel a link.

A link can only move between statuses as follows:

- `Active` can change to `Expired`, `Canceled`, or `Deleted`.
- `Expired` can change to `Active`, by sending a new `expirationDate`, or to `Deleted`.
- `Canceled` can only change to `Deleted`. Canceling is permanent, and the link stays tied to its bill.
- `Deleted` is final. Deleting removes the link from its bill, if the bill is still active or approved, the same as `DELETE /PaymentLink/{payLinkId}`.

Sending a new `expirationDate` for an expired link reactivates it to `Active`, so you don't need to send `status`. Reactivation fails if the bill already has another active payment link.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.PatchOutPaymentLinkAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new PatchOutPaymentLinkRequest { ExpirationDate = "2027-06-01" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paylinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatchOutPaymentLinkRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentLink.<a href="/src/PayabliApi/PaymentLink/PaymentLinkClient.cs">UpdatePayLinkOutFromIdAsync</a>(paylinkId, PaymentPageRequestBodyOut { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymentLinks&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the payment page content for a Pay Out payment link. Use this to change the branding, messaging, payment methods offered, or other page configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentLink.UpdatePayLinkOutFromIdAsync(
    "2325-XXXXXXX-90b1-4598-b6c7-44cdcbf495d7-1234",
    new PaymentPageRequestBodyOut
    {
        ContactUs = new ContactElement
        {
            EmailLabel = "Email",
            Enabled = true,
            Header = "Contact Us",
            Order = 0,
            PaymentIcons = true,
            PhoneLabel = "Phone",
        },
        Logo = new Element { Enabled = true, Order = 0 },
        MessageBeforePaying = new LabelElement
        {
            Enabled = true,
            Label = "Please review your payment details",
            Order = 0,
        },
        Notes = new NoteElement
        {
            Enabled = true,
            Header = "Additional Notes",
            Order = 0,
            Placeholder = "Enter any additional notes here",
            Value = "",
        },
        Page = new PageElement
        {
            Description = "Get paid securely",
            Enabled = true,
            Header = "Payment Page",
            Order = 0,
        },
        PaymentButton = new LabelElement
        {
            Enabled = true,
            Label = "Pay Now",
            Order = 0,
        },
        PaymentMethods = new MethodElementOut
        {
            AllMethodsChecked = true,
            AllowMultipleMethods = true,
            DefaultMethod = "vcard",
            Enabled = true,
            Header = "Payment Methods",
            Methods = new MethodsListOut
            {
                Ach = true,
                Check = true,
                Vcard = true,
            },
            Order = 0,
            ShowPreviewVirtualCard = true,
        },
        Review = new HeaderElement
        {
            Enabled = true,
            Header = "Review Payment",
            Order = 0,
        },
        Settings = new PagelinkSetting { Color = "#000000", Language = "en" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paylinkId:** `string` — ID for the payment link.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PaymentPageRequestBodyOut` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## TokenStorage
<details><summary><code>client.TokenStorage.<a href="/src/PayabliApi/TokenStorage/TokenStorageClient.cs">AddMethodAsync</a>(AddMethodRequest { ... }) -> WithRawResponseTask&lt;AddMethodResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Saves a payment method for reuse. This call exchanges sensitive payment information for a token that can be used to process future transactions. The `referenceId` value in the response is the `storedMethodId` to use with transactions, and the `methodId` to use when you manage the saved payment method.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenStorage.AddMethodAsync(
    new AddMethodRequest
    {
        Body = new RequestTokenStorage
        {
            CustomerData = new PayorDataRequest { CustomerId = 4440 },
            EntryPoint = "8cfec329267",
            FallbackAuth = true,
            FallbackAuthAmount = 100,
            MethodDescription = "Primary Visa card",
            PaymentMethod = new TokenizeCard
            {
                Cardcvv = "123",
                Cardexp = "12/29",
                CardHolder = "John Doe",
                Cardnumber = "4111111111111111",
                Cardzip = "12345",
                Method = "card",
            },
            Source = "api",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AddMethodRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenStorage.<a href="/src/PayabliApi/TokenStorage/TokenStorageClient.cs">GetMethodAsync</a>(methodId, GetMethodRequest { ... }) -> WithRawResponseTask&lt;GetMethodResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves details for a saved payment method.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenStorage.GetMethodAsync(
    "32-8877drt00045632-678",
    new GetMethodRequest { CardExpirationFormat = 1, IncludeTemporary = false }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**methodId:** `string` — The saved payment method ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetMethodRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenStorage.<a href="/src/PayabliApi/TokenStorage/TokenStorageClient.cs">UpdateMethodAsync</a>(methodId, UpdateMethodRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponsePaymethodDelete&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a saved payment method.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenStorage.UpdateMethodAsync(
    "32-8877drt00045632-678",
    new UpdateMethodRequest
    {
        Body = new RequestTokenStorage
        {
            CustomerData = new PayorDataRequest { CustomerId = 4440 },
            EntryPoint = "8cfec329267",
            FallbackAuth = true,
            PaymentMethod = new TokenizeCard
            {
                Cardcvv = "123",
                Cardexp = "12/29",
                CardHolder = "John Doe",
                Cardnumber = "4111111111111111",
                Cardzip = "12345",
                Method = "card",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**methodId:** `string` — The saved payment method ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateMethodRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenStorage.<a href="/src/PayabliApi/TokenStorage/TokenStorageClient.cs">RemoveMethodAsync</a>(methodId) -> WithRawResponseTask&lt;PayabliApiResponsePaymethodDelete&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a saved payment method.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenStorage.RemoveMethodAsync("32-8877drt00045632-678");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**methodId:** `string` — The saved payment method ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Paypoint
<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">GetBasicEntryAsync</a>(entry) -> WithRawResponseTask&lt;GetBasicEntryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the basic details for a paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.GetBasicEntryAsync("8cfec329267");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">GetBasicEntryByIdAsync</a>(idPaypoint) -> WithRawResponseTask&lt;GetBasicEntryByIdResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the basic details for a paypoint by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.GetBasicEntryByIdAsync("198");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idPaypoint:** `string` — Paypoint ID. You can find this value by querying `/api/Query/paypoints/{orgId}`
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">SaveLogoAsync</a>(entry, FileContent { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a paypoint logo.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.SaveLogoAsync("8cfec329267", new FileContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `FileContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">MigrateAsync</a>(PaypointMoveRequest { ... }) -> WithRawResponseTask&lt;MigratePaypointResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Migrates a paypoint to a new parent organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.MigrateAsync(
    new PaypointMoveRequest
    {
        EntryPoint = "8cfec329267",
        NewParentOrganizationId = 900123,
        NotificationRequest = new NotificationRequest
        {
            NotificationUrl = "https://webhook-test.yoursie.com",
            WebHeaderParameters = new List<WebHeaderParameter>()
            {
                new WebHeaderParameter { Key = "testheader", Value = "1234567890" },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PaypointMoveRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">SettingsPageAsync</a>(entry) -> WithRawResponseTask&lt;SettingsQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a paypoint's basic settings like custom fields, identifiers, and invoicing settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.SettingsPageAsync("8cfec329267");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">GetEntryConfigAsync</a>(entry, GetEntryConfigRequest { ... }) -> WithRawResponseTask&lt;GetEntryConfigResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the details for a single paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.GetEntryConfigAsync("8cfec329267", new GetEntryConfigRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetEntryConfigRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">GetPageAsync</a>(entry, subdomain) -> WithRawResponseTask&lt;PayabliPages&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the details for a single payment page for a paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.GetPageAsync("8cfec329267", "pay-your-fees-1");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**subdomain:** `string` — Payment page identifier. The subdomain value is the last portion of the payment page URL. For example, in `https://paypages-sandbox.payabli.com/513823dc10/pay-your-fees-1`, the subdomain is `pay-your-fees-1`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoint.<a href="/src/PayabliApi/Paypoint/PaypointClient.cs">RemovePageAsync</a>(entry, subdomain) -> WithRawResponseTask&lt;PayabliApiResponseGeneric2Part&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a payment page in a paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoint.RemovePageAsync("8cfec329267", "pay-your-fees-1");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**subdomain:** `string` — Payment page identifier. The subdomain value is the last portion of the payment page URL. For example, in `https://paypages-sandbox.payabli.com/513823dc10/pay-your-fees-1`, the subdomain is `pay-your-fees-1`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## HostedPaymentPages
<details><summary><code>client.HostedPaymentPages.<a href="/src/PayabliApi/HostedPaymentPages/HostedPaymentPagesClient.cs">LoadPageAsync</a>(entry, subdomain) -> WithRawResponseTask&lt;PayabliPages&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Loads all of a payment page's details including `pageIdentifier` and `validationCode`. This endpoint requires an `application` API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.HostedPaymentPages.LoadPageAsync("8cfec329267", "pay-your-fees-1");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**subdomain:** `string` — Payment page identifier. The subdomain value is the last part of the payment page URL. For example, in `https://paypages-sandbox.payabli.com/513823dc10/pay-your-fees-1`, the subdomain is `pay-your-fees-1`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.HostedPaymentPages.<a href="/src/PayabliApi/HostedPaymentPages/HostedPaymentPagesClient.cs">NewPageAsync</a>(entry, NewPageRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new payment page for a paypoint.
Note: this operation doesn't create a new paypoint, just a payment page for an existing paypoint. Paypoints are created by the Payabli team when a boarding application is approved.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.HostedPaymentPages.NewPageAsync(
    "8cfec329267",
    new NewPageRequest
    {
        IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA",
        Body = new PayabliPages(),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `NewPageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.HostedPaymentPages.<a href="/src/PayabliApi/HostedPaymentPages/HostedPaymentPagesClient.cs">SavePageAsync</a>(entry, subdomain, PayabliPages { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a payment page in a paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.HostedPaymentPages.SavePageAsync("8cfec329267", "pay-your-fees-1", new PayabliPages());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**subdomain:** `string` — Payment page identifier. The subdomain value is the last part of the payment page URL. For example, in `https://paypages-sandbox.payabli.com/513823dc10/pay-your-fees-1`, the subdomain is `pay-your-fees-1`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayabliPages` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PaymentMethodDomain
<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">AddPaymentMethodDomainAsync</a>(AddPaymentMethodDomainRequest { ... }) -> WithRawResponseTask&lt;AddPaymentMethodDomainApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add a payment method domain to an organization or paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.AddPaymentMethodDomainAsync(
    new AddPaymentMethodDomainRequest
    {
        DomainName = "checkout.example.com",
        EntityId = 109,
        EntityType = "paypoint",
        ApplePay = new AddPaymentMethodDomainRequestApplePay { IsEnabled = true },
        GooglePay = new AddPaymentMethodDomainRequestGooglePay { IsEnabled = true },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AddPaymentMethodDomainRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">CascadePaymentMethodDomainAsync</a>(domainId) -> WithRawResponseTask&lt;PaymentMethodDomainGeneralResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cascades a payment method domain to all child entities. All paypoints and suborganization under this parent will inherit this domain and its settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.CascadePaymentMethodDomainAsync(
    "pmd_b8237fa45c964d8a9ef27160cd42b8c5"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` — The payment method domain's ID in Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">GetPaymentMethodDomainAsync</a>(domainId) -> WithRawResponseTask&lt;PaymentMethodDomainApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the details for a payment method domain.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.GetPaymentMethodDomainAsync(
    "pmd_b8237fa45c964d8a9ef27160cd42b8c5"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` — The payment method domain's ID in Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">DeletePaymentMethodDomainAsync</a>(domainId) -> WithRawResponseTask&lt;DeletePaymentMethodDomainResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a payment method domain. You can't delete an inherited domain, you must delete a domain at the organization level.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.DeletePaymentMethodDomainAsync(
    "pmd_b8237fa45c964d8a9ef27160cd42b8c5"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` — The payment method domain's ID in Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">UpdatePaymentMethodDomainAsync</a>(domainId, UpdatePaymentMethodDomainRequest { ... }) -> WithRawResponseTask&lt;PaymentMethodDomainGeneralResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a payment method domain's configuration values.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.UpdatePaymentMethodDomainAsync(
    "pmd_b8237fa45c964d8a9ef27160cd42b8c5",
    new UpdatePaymentMethodDomainRequest
    {
        ApplePay = new UpdatePaymentMethodDomainRequestWallet { IsEnabled = false },
        GooglePay = new UpdatePaymentMethodDomainRequestWallet { IsEnabled = false },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` — The payment method domain's ID in Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePaymentMethodDomainRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">ListPaymentMethodDomainsAsync</a>(ListPaymentMethodDomainsRequest { ... }) -> WithRawResponseTask&lt;ListPaymentMethodDomainsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get a list of payment method domains that belong to a PSP, organization, or paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.ListPaymentMethodDomainsAsync(
    new ListPaymentMethodDomainsRequest { EntityId = 1147, EntityType = "paypoint" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPaymentMethodDomainsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethodDomain.<a href="/src/PayabliApi/PaymentMethodDomain/PaymentMethodDomainClient.cs">VerifyPaymentMethodDomainAsync</a>(domainId) -> WithRawResponseTask&lt;PaymentMethodDomainGeneralResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Verify a new payment method domain. If verification is successful, Apple Pay is automatically activated for the domain.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethodDomain.VerifyPaymentMethodDomainAsync(
    "pmd_b8237fa45c964d8a9ef27160cd42b8c5"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` — The payment method domain's ID in Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Import
<details><summary><code>client.Import.<a href="/src/PayabliApi/Import/ImportClient.cs">ImportBillsAsync</a>(entry, ImportBillsRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseImport&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import a list of bills from a CSV file. See the [Import Guide](/developers/developer-guides/bills-add#import-bills) for more help and an example file.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Import.ImportBillsAsync("8cfec329267", new ImportBillsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ImportBillsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Import.<a href="/src/PayabliApi/Import/ImportClient.cs">ImportCustomerAsync</a>(entry, ImportCustomerRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseImport&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import a list of customers from a CSV file. See the [Import Guide](/developers/developer-guides/entities-customers#import-customers) for more help and example files.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Import.ImportCustomerAsync("8cfec329267", new ImportCustomerRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ImportCustomerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Import.<a href="/src/PayabliApi/Import/ImportClient.cs">ImportVendorAsync</a>(entry, ImportVendorRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseImport&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import a list of vendors from a CSV file. See the [Import Guide](/developers/developer-guides/entities-vendors#import-vendors) for more help and example files.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Import.ImportVendorAsync("8cfec329267", new ImportVendorRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ImportVendorRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Query
<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchDetailsAsync</a>(entry, ListBatchDetailsRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of batches and their details, including settled and
unsettled transactions for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchDetailsAsync(
    "8cfec329267",
    new ListBatchDetailsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchDetailsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchDetailsOrgAsync</a>(orgId, ListBatchDetailsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of batches and their details, including settled and unsettled transactions for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchDetailsOrgAsync(
    900123,
    new ListBatchDetailsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchDetailsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchesAsync</a>(entry, ListBatchesRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of batches for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchesAsync(
    "8cfec329267",
    new ListBatchesRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchesOrgAsync</a>(orgId, ListBatchesOrgRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of batches for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchesOrgAsync(
    900123,
    new ListBatchesOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchesOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchesOutAsync</a>(entry, ListBatchesOutRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesOutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of MoneyOut batches for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchesOutAsync(
    "8cfec329267",
    new ListBatchesOutRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchesOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListBatchesOutOrgAsync</a>(orgId, ListBatchesOutOrgRequest { ... }) -> WithRawResponseTask&lt;QueryBatchesOutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of MoneyOut batches for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListBatchesOutOrgAsync(
    900123,
    new ListBatchesOutOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBatchesOutOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListChargebacksAsync</a>(entry, ListChargebacksRequest { ... }) -> WithRawResponseTask&lt;QueryChargebacksResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of chargebacks and returned transactions for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListChargebacksAsync(
    "8cfec329267",
    new ListChargebacksRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListChargebacksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListChargebacksOrgAsync</a>(orgId, ListChargebacksOrgRequest { ... }) -> WithRawResponseTask&lt;QueryChargebacksResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of chargebacks and returned transactions for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListChargebacksOrgAsync(
    900123,
    new ListChargebacksOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListChargebacksOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListCustomersAsync</a>(entry, ListCustomersRequest { ... }) -> WithRawResponseTask&lt;QueryCustomerResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of customers for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListCustomersAsync(
    "8cfec329267",
    new ListCustomersRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListCustomersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListCustomersOrgAsync</a>(orgId, ListCustomersOrgRequest { ... }) -> WithRawResponseTask&lt;QueryCustomerResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of customers for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListCustomersOrgAsync(
    900123,
    new ListCustomersOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListCustomersOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListDevicesAsync</a>(entry, ListDevicesRequest { ... }) -> WithRawResponseTask&lt;QueryDeviceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of cloud and AXIUM devices for a single paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response. This endpoint requires the `pos_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListDevicesAsync(
    "8cfec329267",
    new ListDevicesRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(createdDate)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListDevicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListDevicesOrgAsync</a>(orgId, ListDevicesOrgRequest { ... }) -> WithRawResponseTask&lt;QueryDeviceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of cloud and AXIUM devices for a single organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response. This endpoint requires the `pos_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListDevicesOrgAsync(
    900123,
    new ListDevicesOrgRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(createdDate)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListDevicesOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListDeviceOrdersAsync</a>(entry, ListDeviceOrdersRequest { ... }) -> WithRawResponseTask&lt;QueryDeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of device orders for a single paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.

This endpoint requires the `deviceorder_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListDeviceOrdersAsync(
    "8cfec329267",
    new ListDeviceOrdersRequest { LimitRecord = 5 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListDeviceOrdersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListDeviceOrdersOrgAsync</a>(orgId, ListDeviceOrdersOrgRequest { ... }) -> WithRawResponseTask&lt;QueryDeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of device orders for a single organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.

This endpoint requires the `deviceorder_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListDeviceOrdersOrgAsync(
    900123,
    new ListDeviceOrdersOrgRequest { LimitRecord = 5 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListDeviceOrdersOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListNotificationReportsAsync</a>(entry, ListNotificationReportsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseNotificationReports&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of all reports generated in the last 60 days for a single entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListNotificationReportsAsync(
    "8cfec329267",
    new ListNotificationReportsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListNotificationReportsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListNotificationReportsOrgAsync</a>(orgId, ListNotificationReportsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryResponseNotificationReports&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of all reports generated in the last 60 days for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListNotificationReportsOrgAsync(
    900123,
    new ListNotificationReportsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListNotificationReportsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListNotificationsAsync</a>(entry, ListNotificationsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseNotifications&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of notifications for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListNotificationsAsync(
    "8cfec329267",
    new ListNotificationsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListNotificationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListNotificationsOrgAsync</a>(orgId, ListNotificationsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryResponseNotifications&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Return a list of notifications for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListNotificationsOrgAsync(
    900123,
    new ListNotificationsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListNotificationsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListOrganizationsAsync</a>(orgId, ListOrganizationsRequest { ... }) -> WithRawResponseTask&lt;ListOrganizationsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of an organization's suborganizations and their full details such as orgId, users, and settings. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListOrganizationsAsync(
    900123,
    new ListOrganizationsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListPayoutAsync</a>(entry, ListPayoutRequest { ... }) -> WithRawResponseTask&lt;QueryPayoutTransaction&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of money out transactions (payouts) for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListPayoutAsync(
    "8cfec329267",
    new ListPayoutRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListPayoutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListPayoutOrgAsync</a>(orgId, ListPayoutOrgRequest { ... }) -> WithRawResponseTask&lt;QueryPayoutTransaction&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of money out transactions (payouts) for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListPayoutOrgAsync(
    900123,
    new ListPayoutOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListPayoutOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListPaypointsAsync</a>(orgId, ListPaypointsRequest { ... }) -> WithRawResponseTask&lt;QueryEntrypointResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of paypoints in an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListPaypointsAsync(
    900123,
    new ListPaypointsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListPaypointsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListSettlementsAsync</a>(entry, ListSettlementsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseSettlements&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of settled transactions for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListSettlementsAsync(
    "8cfec329267",
    new ListSettlementsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListSettlementsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListSettlementsOrgAsync</a>(orgId, ListSettlementsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryResponseSettlements&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of settled transactions for an organization. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListSettlementsOrgAsync(
    900123,
    new ListSettlementsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListSettlementsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListSubscriptionsAsync</a>(entry, ListSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;QuerySubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of subscriptions for a single paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListSubscriptionsAsync(
    "8cfec329267",
    new ListSubscriptionsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListSubscriptionsOrgAsync</a>(orgId, ListSubscriptionsOrgRequest { ... }) -> WithRawResponseTask&lt;QuerySubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of subscriptions for a single org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListSubscriptionsOrgAsync(
    900123,
    new ListSubscriptionsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListSubscriptionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListPayoutSubscriptionsAsync</a>(entry, ListPayoutSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;QueryPayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of payout subscriptions for a single paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for more information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListPayoutSubscriptionsAsync(
    "8cfec329267",
    new ListPayoutSubscriptionsRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListPayoutSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListPayoutSubscriptionsOrgAsync</a>(orgId, ListPayoutSubscriptionsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryPayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of payout subscriptions for a single org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for more information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListPayoutSubscriptionsOrgAsync(
    900123,
    new ListPayoutSubscriptionsOrgRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListPayoutSubscriptionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransactionsAsync</a>(entry, ListTransactionsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseTransactions&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of transactions for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.

By default, this endpoint returns only transactions from the last 60 days. To query transactions outside of this period, include `transactionDate` filters.

These request parameters filter for transactions between April 1, 2024 and April 9, 2024.

```bash
curl -X GET https://api-sandbox.payabli.com/api/Query/transactions/8cfec329267?limitRecord=20&fromRecord=0&transactionDate(ge)=2024-04-01T00:00:00&transactionDate(le)=2024-04-09T23:59:59 \
  -H 'requestToken: <API TOKEN>'
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransactionsAsync(
    "8cfec329267",
    new ListTransactionsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransactionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransactionsOrgAsync</a>(orgId, ListTransactionsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryResponseTransactions&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of transactions for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.

By default, this endpoint returns only transactions from the last 60 days. To query transactions outside of this period, include `transactionDate` filters.

These request parameters filter for transactions between April 1, 2024 and April 9, 2024.

```bash
curl -X GET "https://api-sandbox.payabli.com/api/Query/transactions/org/1?limitRecord=20&fromRecord=0&transactionDate(ge)=2024-04-01T00:00:00&transactionDate(le)=2024-04-09T23:59:59" \
  -H 'requestToken: <API TOKEN>'
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransactionsOrgAsync(
    900123,
    new ListTransactionsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransactionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransferDetailsAsync</a>(entry, transferId, ListTransfersPaypointRequest { ... }) -> WithRawResponseTask&lt;QueryTransferDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of transfer details records for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransferDetailsAsync(
    "8cfec329267",
    4521,
    new ListTransfersPaypointRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**transferId:** `int` — The numeric identifier for the transfer, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransfersPaypointRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransfersAsync</a>(entry, ListTransfersRequest { ... }) -> WithRawResponseTask&lt;TransferQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of transfers for a paypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransfersAsync(
    "8cfec329267",
    new ListTransfersRequest { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransfersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransfersOrgAsync</a>(orgId, ListTransfersRequestOrg { ... }) -> WithRawResponseTask&lt;TransferQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of transfers for an org. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransfersOrgAsync(
    900123,
    new ListTransfersRequestOrg { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `long` — Organization ID. Unique identifier assigned to an org by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransfersRequestOrg` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransfersOutOrgAsync</a>(orgId, ListTransfersOutOrgRequest { ... }) -> WithRawResponseTask&lt;TransferOutQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of outbound transfers for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransfersOutOrgAsync(
    900123,
    new ListTransfersOutOrgRequest { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransfersOutOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransfersOutPaypointAsync</a>(entry, ListTransfersOutPaypointRequest { ... }) -> WithRawResponseTask&lt;TransferOutQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of outbound transfers for a paypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransfersOutPaypointAsync(
    "8cfec329267",
    new ListTransfersOutPaypointRequest { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransfersOutPaypointRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListTransferDetailsOutAsync</a>(entry, transferId, ListTransferDetailsOutRequest { ... }) -> WithRawResponseTask&lt;TransferOutDetailQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details for a specific outbound transfer. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListTransferDetailsOutAsync(
    "8cfec329267",
    4521,
    new ListTransferDetailsOutRequest { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**transferId:** `int` — The numeric identifier for the transfer, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTransferDetailsOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListUsersOrgAsync</a>(orgId, ListUsersOrgRequest { ... }) -> WithRawResponseTask&lt;QueryUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of users for an org. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListUsersOrgAsync(
    900123,
    new ListUsersOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUsersOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListUsersPaypointAsync</a>(entry, ListUsersPaypointRequest { ... }) -> WithRawResponseTask&lt;QueryUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get list of users for a paypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListUsersPaypointAsync(
    "8cfec329267",
    new ListUsersPaypointRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUsersPaypointRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVendorsAsync</a>(entry, ListVendorsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseVendors&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of vendors for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVendorsAsync(
    "8cfec329267",
    new ListVendorsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVendorsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVendorsOrgAsync</a>(orgId, ListVendorsOrgRequest { ... }) -> WithRawResponseTask&lt;QueryResponseVendors&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of vendors for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVendorsOrgAsync(
    900123,
    new ListVendorsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVendorsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVcardsAsync</a>(entry, ListVcardsRequest { ... }) -> WithRawResponseTask&lt;VCardQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of vcards (virtual credit cards) issued for an entrypoint. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVcardsAsync(
    "8cfec329267",
    new ListVcardsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVcardsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVcardsTransactionsAsync</a>(entry, ListVcardsTransactionsRequest { ... }) -> WithRawResponseTask&lt;VCardTransactionQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of virtual card transactions for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVcardsTransactionsAsync(
    "8cfec329267",
    new ListVcardsTransactionsRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(CreatedOn)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVcardsTransactionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVcardsTransactionsOrgAsync</a>(orgId, ListVcardsTransactionsOrgRequest { ... }) -> WithRawResponseTask&lt;VCardTransactionQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of virtual card transactions for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVcardsTransactionsOrgAsync(
    900123,
    new ListVcardsTransactionsOrgRequest
    {
        FromRecord = 0,
        LimitRecord = 20,
        SortBy = "desc(CreatedOn)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVcardsTransactionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Query.<a href="/src/PayabliApi/Query/QueryClient.cs">ListVcardsOrgAsync</a>(orgId, ListVcardsOrgRequest { ... }) -> WithRawResponseTask&lt;VCardQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of vcards (virtual credit cards) issued for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Query.ListVcardsOrgAsync(
    900123,
    new ListVcardsOrgRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListVcardsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Ocr
<details><summary><code>client.Ocr.<a href="/src/PayabliApi/Ocr/OcrClient.cs">OcrDocumentFormAsync</a>(typeResult, OcrDocumentFormRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseOcr&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to upload a document file for OCR processing as `multipart/form-data`, with the file in a field named `file`. The accepted file formats include PDF, JPG, JPEG, PNG, and GIF. Specify the desired type of result (either 'bill' or 'invoice') in the path parameter `typeResult`. The response will contain the OCR processing results, including extracted data such as bill number, vendor information, bill items, and more. To send the file as a Base64-encoded string in a JSON body instead, use `ocrDocumentJson`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Ocr.OcrDocumentFormAsync("typeResult", new OcrDocumentFormRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**typeResult:** `string` — The type of object to create in Payabli. Accepted values are `bill` and `invoice`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `OcrDocumentFormRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Ocr.<a href="/src/PayabliApi/Ocr/OcrClient.cs">OcrDocumentJsonAsync</a>(typeResult, OcrDocumentJsonRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseOcr&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to submit a Base64-encoded image file for OCR processing. The accepted file formats include PDF, JPG, JPEG, PNG, and GIF. Specify the desired type of result (either 'bill' or 'invoice') in the path parameter `typeResult`. The response will contain the OCR processing results, including extracted data such as bill number, vendor information, bill items, and more.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Ocr.OcrDocumentJsonAsync("typeResult", new OcrDocumentJsonRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**typeResult:** `string` — The type of object to create in Payabli. Accepted values are `bill` and `invoice`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `OcrDocumentJsonRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Notificationlogs
<details><summary><code>client.Notificationlogs.<a href="/src/PayabliApi/Notificationlogs/NotificationlogsClient.cs">SearchNotificationLogsAsync</a>(SearchNotificationLogsRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;NotificationLog&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Search notification logs with filtering and pagination.
  - Start date and end date cannot be more than 30 days apart
  - Either `orgId` or `paypointId` must be provided

This endpoint requires the `notifications_create` OR `notifications_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notificationlogs.SearchNotificationLogsAsync(
    new SearchNotificationLogsRequest
    {
        PageSize = 20,
        StartDate = new DateTime(2024, 01, 01, 00, 00, 00, 000),
        EndDate = new DateTime(2024, 01, 31, 23, 59, 59, 000),
        OrgId = 900123,
        NotificationEvent = "approvedpayment",
        Succeeded = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchNotificationLogsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notificationlogs.<a href="/src/PayabliApi/Notificationlogs/NotificationlogsClient.cs">GetNotificationLogAsync</a>(uuid) -> WithRawResponseTask&lt;NotificationLogDetail&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get detailed information for a specific notification log entry.
This endpoint requires the `notifications_create` OR `notifications_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notificationlogs.GetNotificationLogAsync("550e8400-e29b-41d4-a716-446655440000");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The notification log entry.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notificationlogs.<a href="/src/PayabliApi/Notificationlogs/NotificationlogsClient.cs">RetryNotificationLogAsync</a>(uuid) -> WithRawResponseTask&lt;NotificationRetryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retry sending a specific notification.

**Permissions:** notifications_create
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notificationlogs.RetryNotificationLogAsync("550e8400-e29b-41d4-a716-446655440000");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — Unique id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notificationlogs.<a href="/src/PayabliApi/Notificationlogs/NotificationlogsClient.cs">BulkRetryNotificationLogsAsync</a>(IEnumerable&lt;string&gt; { ... }) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retry sending multiple notifications (maximum 50 IDs).
This is an async process, so use the search endpoint again to check the notification status.

This endpoint requires the `notifications_create` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notificationlogs.BulkRetryNotificationLogsAsync(
    new List<string>() { "string", "string" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Device
<details><summary><code>client.Device.<a href="/src/PayabliApi/Device/DeviceClient.cs">ChallengeAsync</a>(entry) -> WithRawResponseTask&lt;DeviceChallengeResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a one-time, 6-digit verification code for activating a
semi-integrated card-present device in a paypoint. This endpoint is
for AXIUM devices only. After calling this endpoint, an operator
enters the returned code on the device's terminal, along with a
device name, to register the device to the paypoint resolved from
`{entry}`.

A code expires 5 minutes after it's issued. A paypoint can have several
codes active at once — for example, when activating a batch of devices —
and a code binds to whichever device enters it first.

Authenticate with an OAuth2 bearer token that has the `device_registry` scope.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Device.ChallengeAsync("8cfec329267");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Device.<a href="/src/PayabliApi/Device/DeviceClient.cs">UpdateStatusAsync</a>(entry, deviceId, DeviceStatusRequest { ... }) -> WithRawResponseTask&lt;DeviceLifecycleResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deactivates or activates a semi-integrated or standalone device that
Payabli manages, such as an AXIUM device. Set `deviceStatus` to `0` to
deactivate the device, or to `1` to activate it again.

A deactivated device keeps its registration and history, but it refuses
new sales and authorizations with error `E7070`. You can deactivate a
device that's `Active` or `Pending`, and activate a device that's
`Inactive`. Any other change returns `409`.

To remove a device from its paypoint for good, unregister it instead.
See [Manage AXIUM devices](/guides/pay-in-developer-devices-axium-manage).

Requires one of the `device_operation`, `device_update`, or
`pos_create` permissions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Device.UpdateStatusAsync(
    "8cfec329267",
    "499585-389fj484-3jcj8hj3",
    new DeviceStatusRequest { DeviceStatus = 0 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**deviceId:** `string` — The device's ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeviceStatusRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Device.<a href="/src/PayabliApi/Device/DeviceClient.cs">UnregisterAsync</a>(entry, deviceId) -> WithRawResponseTask&lt;DeviceLifecycleResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Starts unregistering a semi-integrated or standalone device that
Payabli manages, such as an AXIUM device. You can unregister a device
that's `Active` or `Inactive`.

Payabli sends the unregister command to the device and moves it to
`Unregistering` (`4`). The device can't take payments from this point.
When the device next connects and confirms, it moves to `Unregistered`
(`5`). If the device will never connect again, for example because it's
lost, use
[Force unregister a device](/developers/api-reference/device/force-unregister-device)
to move it to `Unregistered`.

You can't undo an unregistration. To use the device again, register it
with a new activation code. Payabli adds it as a new device with a new
`deviceId`.

Sending this request for a device that's already `Unregistering` or
`Unregistered` changes nothing and returns `200` with the device's
current status.

Requires one of the `device_delete` or `pos_delete` permissions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Device.UnregisterAsync("8cfec329267", "499585-389fj484-3jcj8hj3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**deviceId:** `string` — The device's ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Device.<a href="/src/PayabliApi/Device/DeviceClient.cs">ForceUnregisterAsync</a>(entry, deviceId) -> WithRawResponseTask&lt;DeviceLifecycleResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Finishes unregistering a device that's stuck in `Unregistering` (`4`)
without waiting for the device to confirm. Use it only for a device you
no longer have, for example because it's lost. The device moves to
`Unregistered` (`5`), and its credentials are revoked right away. The
device can't be activated again, the same as after a normal
unregistration. To use it again, register it with a new activation
code. If you still have the device, keep it connected so it can confirm
the unregistration instead.

Start the unregistration with
[Unregister a device](/developers/api-reference/device/unregister-device)
first. A device in any other status returns `409`.

Requires one of the `device_delete` or `pos_delete` permissions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Device.ForceUnregisterAsync("8cfec329267", "499585-389fj484-3jcj8hj3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**deviceId:** `string` — The device's ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## TapToPay
<details><summary><code>client.Taptopay.<a href="/src/PayabliApi/Taptopay/TaptopayClient.cs">ActivationChallengeAsync</a>(TapToPayActivationChallengeRequest { ... }) -> WithRawResponseTask&lt;TapToPayActivationChallengeResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Issues a short-lived activation code for a Tap to Pay device in the
`Pending` state. This endpoint is for Tap to Pay devices only.
Deliver the code to the device to complete activation.

A code is valid for 30 minutes after it's issued. Calling this
endpoint again for the same device before the code expires returns
the same code, with `alreadyIssued` set to `true`, instead of
generating a new one. A new code is only generated when no valid
code exists.

Authenticate with an OAuth2 bearer token that has the `pos_create`
permission. See [Accept Tap to Pay payments](/guides/pay-in-developer-tap-to-pay)
for the full integration guide.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Taptopay.ActivationChallengeAsync(
    new TapToPayActivationChallengeRequest
    {
        Entry = "8cfec329267",
        DeviceId = "499585-389fj484-3jcj8hj3",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TapToPayActivationChallengeRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## DeviceOrder
<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">GetDeviceOrderingEnabledAsync</a>(entry) -> WithRawResponseTask&lt;DeviceOrderEnabledResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Checks whether device ordering is enabled for an organization or
paypoint. Call this first, and hide device ordering from your users
when `enabled` is `false`.

This endpoint always returns `200`. If you aren't authorized for the
entry, it returns `false`, so you can't use it to check whether an
entry exists.

This endpoint requires one of the `deviceorder_read` or `pos_read` permissions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.GetDeviceOrderingEnabledAsync("8cfec329267");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">GetDeviceOrderCatalogAsync</a>() -> WithRawResponseTask&lt;DeviceOrderCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the devices you can order, the available payment options, the
shipping carriers Payabli uses, and the URL of the terms the buyer must
accept before you submit an order.

This endpoint requires the `deviceorder_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.GetDeviceOrderCatalogAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">GetDeviceOrderRecipientsAsync</a>() -> WithRawResponseTask&lt;DeviceOrderRecipientsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the organizations and paypoints you can order devices for.
Partners see their own organizations and everything beneath them.

This endpoint requires the `deviceorder_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.GetDeviceOrderRecipientsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">SubmitDeviceOrderAsync</a>(SubmitDeviceOrderRequest { ... }) -> WithRawResponseTask&lt;DeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Places a device order. Payabli prices every line from the device
catalog, so the request carries no amounts and no card data.

After you place the order, its `payment.paymentStatus` is `Pending`.
Collect the card with the embedded component and pay for the order
with `POST /DeviceOrder/{orderNumber}/pay`.

This endpoint requires an `Idempotency-Key` header. If you send the
same key again, Payabli returns the original order instead of creating
a new one.

This endpoint requires the `deviceorder_create` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.SubmitDeviceOrderAsync(
    new SubmitDeviceOrderRequest
    {
        IdempotencyKey = "a3f1c9e2-order-2026-10-16",
        EntryName = "8cfec329267",
        Lines = new List<DeviceOrderLine>()
        {
            new DeviceOrderLine { DeviceProfileId = 67, Quantity = 1 },
        },
        BillTo = new DeviceOrderAddress
        {
            Line1 = "123 Main St",
            City = "Austin",
            State = "TX",
            Zip = "78701",
            Country = "US",
        },
        ShipTo = new DeviceOrderAddress
        {
            Line1 = "123 Main St",
            City = "Austin",
            State = "TX",
            Zip = "78701",
            Country = "US",
        },
        ContactName = "Jordan Smith",
        ContactEmail = "jordan.smith@example.com",
        ContactPhone = "5555550100",
        PaymentOption = DeviceOrderPaymentOption.PayNow,
        TermsAccepted = true,
        PayInline = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SubmitDeviceOrderRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">GetDeviceOrderAsync</a>(orderNumber) -> WithRawResponseTask&lt;DeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a device order, including its lines, payment details,
shipment tracking, and history.

Every order response includes `allowedNextStates`, the statuses you can
move the order to from its current status. Use it to decide what to
show your users, instead of building the order lifecycle into your code.

This endpoint requires the `deviceorder_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.GetDeviceOrderAsync("DO-000035");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orderNumber:** `string` — The order number.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">PayDeviceOrderAsync</a>(orderNumber, PayDeviceOrderRequest { ... }) -> WithRawResponseTask&lt;DeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Pays a `PayNow` order by card. First, load the embedded component with
your own public token and `temporaryToken: true` to collect the card.
Then send the temporary token ID it returns as `storedMethodId`. This
endpoint accepts cards only.

A temporary token can be used only once, even when the card is
declined. If the card is declined, this endpoint returns `402` and the
order isn't affected. Tokenize the card again and call this endpoint
with the new ID. Don't place the order again.

This endpoint requires the `deviceorder_create` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.PayDeviceOrderAsync(
    "DO-000035",
    new PayDeviceOrderRequest { StoredMethodId = "5084e643-a817-438c-adce-aed156326aae-854468" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orderNumber:** `string` — The order number.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayDeviceOrderRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceOrder.<a href="/src/PayabliApi/DeviceOrder/DeviceOrderClient.cs">CancelDeviceOrderAsync</a>(orderNumber, CancelDeviceOrderRequest { ... }) -> WithRawResponseTask&lt;DeviceOrderResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancels a device order that's still `Placed`, meaning it isn't paid
yet. For any other status, this endpoint returns `409`.

To cancel an order that's already paid, contact Payabli. Payabli
reverses the charge before it cancels a paid order. If Payabli can't
reverse the charge, the order stays `Paid`.

This endpoint requires the `deviceorder_update` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceOrder.CancelDeviceOrderAsync(
    "DO-000036",
    new CancelDeviceOrderRequest { Reason = "Ordered the wrong device" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orderNumber:** `string` — The order number.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CancelDeviceOrderRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Cloud
<details><summary><code>client.Cloud.<a href="/src/PayabliApi/Cloud/CloudClient.cs">AddDeviceAsync</a>(entry, DeviceEntry { ... }) -> WithRawResponseTask&lt;AddDeviceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Register a cloud device to an entrypoint. See [Devices Quickstart](/developers/developer-guides/devices-quickstart#devices-quickstart) for a complete guide.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Cloud.AddDeviceAsync(
    "8cfec329267",
    new DeviceEntry { RegistrationCode = "YS7DS5", Description = "Front Desk POS" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeviceEntry` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Cloud.<a href="/src/PayabliApi/Cloud/CloudClient.cs">RemoveDeviceAsync</a>(entry, deviceId) -> WithRawResponseTask&lt;RemoveDeviceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a cloud device from an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Cloud.RemoveDeviceAsync("8cfec329267", "499585-389fj484-3jcj8hj3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**deviceId:** `string` — ID of the cloud device.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Cloud.<a href="/src/PayabliApi/Cloud/CloudClient.cs">HistoryDeviceAsync</a>(entry, deviceId) -> WithRawResponseTask&lt;CloudQueryApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the registration history for a device.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Cloud.HistoryDeviceAsync("8cfec329267", "499585-389fj484-3jcj8hj3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**deviceId:** `string` — ID of the cloud device.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Cloud.<a href="/src/PayabliApi/Cloud/CloudClient.cs">ListDeviceAsync</a>(entry, ListDeviceRequest { ... }) -> WithRawResponseTask&lt;CloudQueryApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use [List devices by paypoint](/developers/api-reference/get-list-of-devices-for-a-paypoint) instead, which supports filters, sorting, and pagination.

Get a list of cloud devices registered to an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Cloud.ListDeviceAsync("8cfec329267", new ListDeviceRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListDeviceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## LineItem
<details><summary><code>client.LineItem.<a href="/src/PayabliApi/LineItem/LineItemClient.cs">AddItemAsync</a>(entry, AddItemRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponse6&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds products and services to an entrypoint's catalog. These are used as line items for invoicing and transactions. In the response, "responseData" displays the item's code.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LineItem.AddItemAsync(
    "8cfec329267",
    new AddItemRequest
    {
        Body = new LineItem
        {
            ItemProductCode = "M-DEPOSIT",
            ItemProductName = "Materials deposit",
            ItemDescription = "Deposit for materials",
            ItemCommodityCode = "010",
            ItemUnitOfMeasure = "SqFt",
            ItemCost = 12.45,
            ItemQty = 1,
            ItemMode = 0,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddItemRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LineItem.<a href="/src/PayabliApi/LineItem/LineItemClient.cs">GetItemAsync</a>(lineItemId) -> WithRawResponseTask&lt;LineItemQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an item by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LineItem.GetItemAsync(700);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**lineItemId:** `int` — ID for the line item (also known as a product, service, or item).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LineItem.<a href="/src/PayabliApi/LineItem/LineItemClient.cs">UpdateItemAsync</a>(lineItemId, LineItem { ... }) -> WithRawResponseTask&lt;PayabliApiResponse6&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an item.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LineItem.UpdateItemAsync(700, new LineItem { ItemCost = 12.45, ItemQty = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**lineItemId:** `int` — ID for the line item (also known as a product, service, or item).
    
</dd>
</dl>

<dl>
<dd>

**request:** `LineItem` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LineItem.<a href="/src/PayabliApi/LineItem/LineItemClient.cs">DeleteItemAsync</a>(lineItemId) -> WithRawResponseTask&lt;DeleteItemResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes an item.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LineItem.DeleteItemAsync(700);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**lineItemId:** `int` — ID for the line item (also known as a product, service, or item).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LineItem.<a href="/src/PayabliApi/LineItem/LineItemClient.cs">ListLineItemsAsync</a>(entry, ListLineItemsRequest { ... }) -> WithRawResponseTask&lt;QueryResponseItems&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a list of line items and their details from an entrypoint. Line items are also known as items, products, and services. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LineItem.ListLineItemsAsync(
    "8cfec329267",
    new ListLineItemsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListLineItemsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Businesses
<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">ListBusinessesAsync</a>(ListBusinessesBusinessesRequest { ... }) -> WithRawResponseTask&lt;ListBusinessesEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists businesses with optional filtering and pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.ListBusinessesAsync(
    new ListBusinessesBusinessesRequest { Limit = 1, Page = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBusinessesBusinessesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">CreateBusinessAsync</a>(CreateBusinessRequest { ... }) -> WithRawResponseTask&lt;BusinessCreatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a business, the legal entity behind a paypoint. New businesses
start in `Draft`. Set `parentReference` to the organization 
the business belongs to, or omit it to use the organization your
credential belongs to.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.CreateBusinessAsync(
    new CreateBusinessRequest
    {
        LegalName = "Rose Gardens LLC",
        LegalStructure = CreateBusinessRequestLegalStructure.Llc,
        ExternalId = "rg-001",
        Website = "https://example.com",
        Phone = new List<string>() { "3055551212" },
        Emails = new List<string>() { "ops@example.com" },
        MerchantCatCode = "5814",
        LegalAddress = new LegalAddress
        {
            AddressLine1 = "200 Sesame Blvd",
            AddressLine2 = "Suite 150",
            CityLocality = "New York",
            StateProvince = "NY",
            PostalCode = "10001",
            Country = "US",
        },
        PaymentMethods = new List<BusinessPaymentMethod>()
        {
            new BusinessPaymentMethod
            {
                Type = "bank_account",
                Name = "Operating account",
                FinancialInstitution = "Bank of Example",
                OwnerType = "business",
                AccountType = "checking",
                AccountNumber = "123456789",
                RoutingNumber = "021000021",
                Usage = new List<string>() { "deposits", "billing" },
                IsDefault = true,
            },
            new BusinessPaymentMethod
            {
                Type = "bank_account",
                Name = "Payout account",
                FinancialInstitution = "Bank of Example",
                OwnerType = "business",
                AccountType = "checking",
                AccountNumber = "987654321",
                RoutingNumber = "021000021",
                Usage = new List<string>() { "payOutFunding" },
                IsDefault = false,
            },
        },
        TaxReference = "477498993",
        ParentReference = "8cfec329267",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBusinessRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">GetBusinessAsync</a>(businessReference) -> WithRawResponseTask&lt;BusinessDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a business by reference. Sensitive fields such as `taxReference` are masked.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.GetBusinessAsync("019fed1a-3d6e-75d3-a81e-cba3874b0a55");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">DeactivateBusinessAsync</a>(businessReference, DeactivateBusinessRequest { ... }) -> WithRawResponseTask&lt;BusinessDeactivatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deactivates a business. This is a soft delete: the business moves to
`Deactivated` and the record is kept.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.DeactivateBusinessAsync(
    "019fed33-615d-77b6-afaa-46e7ac9bf36e",
    new DeactivateBusinessRequest { Reason = "Duplicate record" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeactivateBusinessRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">UpdateBusinessAsync</a>(businessReference, UpdateBusinessRequest { ... }) -> WithRawResponseTask&lt;BusinessUpdatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a business. Send only the fields you want
to change. To change the business's legal address, send
`legalAddress` with the parts you want to change.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.UpdateBusinessAsync(
    "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
    new UpdateBusinessRequest { Website = "https://example.org" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBusinessRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">GetBusinessUnmaskedAsync</a>(businessReference) -> WithRawResponseTask&lt;BusinessDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a business by reference with sensitive fields unmasked.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.GetBusinessUnmaskedAsync("019fed1a-3d6e-75d3-a81e-cba3874b0a55");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">ListBusinessAddressesAsync</a>(businessReference) -> WithRawResponseTask&lt;BusinessAddressListEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the business's legal address and the addresses that belong to
each of its locations (paypoints). Only locations that have their own
addresses are listed, oldest first. The response isn't paged.

To change the legal address, use
[Update a business](/developers/api-reference/businesses/update-a-business)
with `legalAddress`. To manage one location's addresses, use
[Replace a paypoint's addresses](/developers/api-reference/paypoints/replace-paypoint-addresses).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.ListBusinessAddressesAsync("019fed1a-3d6e-75d3-a81e-cba3874b0a55");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">ListBusinessPeopleAsync</a>(businessReference) -> WithRawResponseTask&lt;BusinessPersonListEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the people linked to a business, each with the relationship's role, ownership, and relationship-scoped contact details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.ListBusinessPeopleAsync("019fed1a-3d6e-75d3-a81e-cba3874b0a55");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">LinkBusinessPersonAsync</a>(businessReference, LinkBusinessPersonRequest { ... }) -> WithRawResponseTask&lt;BusinessPersonEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Links an existing person to a business, setting the relationship's role, ownership, primary-controller flag, contact fields, and addresses.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.LinkBusinessPersonAsync(
    "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
    new LinkBusinessPersonRequest
    {
        PersonReference = "01a0014d-ce1a-7110-9bac-c4c59647a88d",
        PersonType = PersonType.Owner,
        OwnershipPercentage = 100,
        IsPrimaryController = true,
        IsSigner = true,
        Title = "CEO",
        PrimaryEmail = "contact@example.com",
        SecondaryEmail = "contact.alt@example.net",
        PrimaryPhoneNumber = "3055551212",
        SecondaryPhoneNumber = "3055559876",
        BillingAddress = new PersonAddressRequest
        {
            AddressLine1 = "123 Main Street",
            CityLocality = "Miami",
            StateProvince = "FL",
            PostalCode = "33101",
            Country = "US",
            Type = PersonAddressType.Billing,
        },
        MailingAddress = new PersonAddressRequest
        {
            AddressLine1 = "456 Oak Avenue",
            CityLocality = "Miami",
            StateProvince = "FL",
            PostalCode = "33102",
            Country = "US",
            Type = PersonAddressType.Mailing,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**request:** `LinkBusinessPersonRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">GetBusinessPersonAsync</a>(businessReference, personReference) -> WithRawResponseTask&lt;BusinessPersonEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a single business-person link by the person's reference.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.GetBusinessPersonAsync(
    "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
    "01a0014d-ce1a-7110-9bac-c4c59647a88d"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">UnlinkBusinessPersonAsync</a>(businessReference, personReference) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the link between a person and a business. The person record itself isn't deleted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.UnlinkBusinessPersonAsync(
    "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
    "01a0014d-ce1a-7110-9bac-c4c59647a88d"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Businesses.<a href="/src/PayabliApi/Businesses/BusinessesClient.cs">UpdateBusinessPersonAsync</a>(businessReference, personReference, UpdateBusinessPersonRequest { ... }) -> WithRawResponseTask&lt;BusinessPersonEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a business-person link. Send only the fields you want to change; omitted fields are kept.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Businesses.UpdateBusinessPersonAsync(
    "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
    "01a0014d-ce1a-7110-9bac-c4c59647a88d",
    new UpdateBusinessPersonRequest
    {
        PrimaryEmail = "updated.contact@example.com",
        IsPrimaryController = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**businessReference:** `string` — The business reference (`businessUuid`).
    
</dd>
</dl>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBusinessPersonRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## People
<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">ListPeopleAsync</a>(ListPeoplePeopleRequest { ... }) -> WithRawResponseTask&lt;ListPeopleEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists people with optional filtering and pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.ListPeopleAsync(new ListPeoplePeopleRequest { Limit = 1, Page = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPeoplePeopleRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">CreatePersonAsync</a>(CreatePersonRequest { ... }) -> WithRawResponseTask&lt;PersonDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a person, an individual associated with a business such as an
owner, director, or signer. Include a `businessRelationship` object to
link the person to a business on create; the business reference, role
(`personType`), and `ownershipPercentage` go inside that object.

A person's job `title` and whether they're the signer (`isSigner`) also
belong to the business link, so send them inside `businessRelationship`.
A top-level `title` returns a `400` with the message
`title moved into the businessRelationship object; send them there instead of at the top level.`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.CreatePersonAsync(
    new CreatePersonRequest
    {
        FirstName = "Marcus",
        MiddleName = "James",
        LastName = "Delgado",
        PrimaryEmail = "marcus.delgado@example.com",
        SecondaryEmail = "m.delgado@example.net",
        PrimaryPhoneNumber = "3055551212",
        SecondaryPhoneNumber = "3055559876",
        DateOfBirth = "1985-03-14",
        Ssn = "412-55-9021",
        Nationality = "US",
        DriversLicenseNumber = "D1234567",
        DriversLicenseState = "FL",
        ExternalId = "person-001",
        CustomData = new Dictionary<string, object?>() { { "department", "finance" } },
        Addresses = new List<PersonAddressRequest>()
        {
            new PersonAddressRequest
            {
                AddressLine1 = "123 Main Street",
                AddressLine2 = "Suite 400",
                CityLocality = "Miami",
                StateProvince = "FL",
                PostalCode = "33101",
                Country = "US",
                Type = PersonAddressType.Legal,
            },
        },
        IdentificationDocuments = new List<IdentificationDocumentRequest>()
        {
            new IdentificationDocumentRequest
            {
                Type = "passport",
                Number = "X1234567",
                IssuingCountry = "US",
                ExpirationDate = "2030-06-30",
            },
        },
        BusinessRelationship = new BusinessRelationshipRequest
        {
            BusinessReference = "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
            PersonType = PersonType.Owner,
            OwnershipPercentage = 100,
            IsPrimaryController = true,
            IsSigner = true,
            Title = "CEO",
            PrimaryEmail = "contact@example.com",
            SecondaryEmail = "contact.alt@example.net",
            PrimaryPhoneNumber = "3055551212",
            SecondaryPhoneNumber = "3055559876",
            BillingAddress = new PersonAddressRequest
            {
                AddressLine1 = "123 Main Street",
                CityLocality = "Miami",
                StateProvince = "FL",
                PostalCode = "33101",
                Country = "US",
                Type = PersonAddressType.Billing,
            },
            MailingAddress = new PersonAddressRequest
            {
                AddressLine1 = "456 Oak Avenue",
                CityLocality = "Miami",
                StateProvince = "FL",
                PostalCode = "33102",
                Country = "US",
                Type = PersonAddressType.Mailing,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePersonRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">GetPersonAsync</a>(personReference) -> WithRawResponseTask&lt;PersonDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a person by reference. Sensitive fields such as `ssn` are masked.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.GetPersonAsync("01a0014d-ce1a-7110-9bac-c4c59647a88d");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">UpdatePersonAsync</a>(personReference, UpdatePersonRequest { ... }) -> WithRawResponseTask&lt;PersonUpdatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a person. Send only the fields you want to change.

A person's job title belongs to their business link, not the person. Sending `title` in any form, including `null`, returns a `400` with the message `title moved to the business relationship; update it with PATCH /api/v2/businesses/{businessReference}/people/{personReference}.`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.UpdatePersonAsync(
    "01a0014d-ce1a-7110-9bac-c4c59647a88d",
    new UpdatePersonRequest { PrimaryPhoneNumber = "3055550199" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePersonRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">GetPersonUnmaskedAsync</a>(personReference) -> WithRawResponseTask&lt;PersonDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a person by reference with sensitive fields unmasked.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.GetPersonUnmaskedAsync("01a0014d-ce1a-7110-9bac-c4c59647a88d");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**personReference:** `string` — The person reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">SearchPeopleAsync</a>(SearchPeopleRequest { ... }) -> WithRawResponseTask&lt;PeopleSearchEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for people by identity attributes during boarding. The search
covers every business in your organization, so use it to find a person
before you create them again. To read the people already on a
paypoint's business, use a standard `GET` instead.
Provide at least one of `firstName` or `lastName`. Each result has a
`matchScore` showing how closely it matches, and an external identity
vendor can enrich the results. Each result's `dateOfBirth` is masked.
To get the full value, use the unmasked search.
Requires the `people_read` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.SearchPeopleAsync(
    new SearchPeopleRequest
    {
        Entry = "8cfec329267",
        OrgId = 900123,
        Body = new Dictionary<object, object?>()
        {
            { "firstName", "Marcus" },
            { "lastName", "Delgado" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchPeopleRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.People.<a href="/src/PayabliApi/People/PeopleClient.cs">SearchPeopleUnmaskedAsync</a>(SearchPeopleUnmaskedRequest { ... }) -> WithRawResponseTask&lt;PeopleSearchEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for people by identity attributes during boarding, and returns
each result's `dateOfBirth` unmasked. The query parameters, request
body, and other response fields match the standard people search.
Provide at least one of `firstName` or `lastName`.
Requires the `people_read_sensitive` permission. The standard search
requires `people_read`, which isn't enough for this endpoint. A caller
without `people_read_sensitive` gets `403 Forbidden` with an empty
response body.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.People.SearchPeopleUnmaskedAsync(
    new SearchPeopleUnmaskedRequest
    {
        Entry = "8cfec329267",
        OrgId = 900123,
        Body = new Dictionary<object, object?>()
        {
            { "firstName", "Marcus" },
            { "lastName", "Delgado" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchPeopleUnmaskedRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Paypoints
<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">ListPaypointsAsync</a>(ListPaypointsPaypointsRequest { ... }) -> WithRawResponseTask&lt;ListPaypointsEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists paypoints with optional filtering and pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.ListPaypointsAsync(
    new ListPaypointsPaypointsRequest { Limit = 1, Page = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPaypointsPaypointsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">CreatePaypointAsync</a>(OneOf&lt;CreatePaypointWithBusinessReference, CreatePaypointWithInlineBusiness, CreatePaypointAllFields&gt; { ... }) -> WithRawResponseTask&lt;PaypointCreatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a paypoint. New paypoints start in `pending`. Provide exactly
one of `businessReference` (an existing business) or `business` (to
create the business inline).

To give the location its own addresses, such as the `physical`
address where it operates, send `addresses`. A location without its
own `physical` address uses the business's legal address.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.CreatePaypointAsync(
    new CreatePaypointWithBusinessReference
    {
        BusinessReference = "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
        PaypointType = "merchant",
        DoingBusinessAs = "Rose Gardens",
        Description = "Boutique flower shop",
        Website = "https://example.com",
        CustomerServiceEmail = "support@example.com",
        CustomerServicePhone = "3055551212",
        Timezone = "America/New_York",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OneOf<CreatePaypointWithBusinessReference, CreatePaypointWithInlineBusiness, CreatePaypointAllFields>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">GetPaypointAsync</a>(paypointReference) -> WithRawResponseTask&lt;PaypointDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a paypoint by reference.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.GetPaypointAsync("019ff064-c690-7679-a73e-688418aadc7c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointReference:** `string` — The paypoint reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">UpdatePaypointAsync</a>(paypointReference, UpdatePaypointRequest { ... }) -> WithRawResponseTask&lt;PaypointUpdatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a paypoint. Send only the fields you want to change.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.UpdatePaypointAsync(
    "019ff064-c690-7679-a73e-688418aadc7c",
    new UpdatePaypointRequest { Description = "Updated description" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointReference:** `string` — The paypoint reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePaypointRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">GetPaypointAddressesAsync</a>(paypointReference) -> WithRawResponseTask&lt;PaypointAddressSetEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a location's own addresses and the address Payabli uses for
the location. `locationAddress` is the location's own complete
`physical` address, or else the business's complete legal address.
`locationSource` says which one it is.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.GetPaypointAddressesAsync("019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointReference:** `string` — The paypoint reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">ReplacePaypointAddressesAsync</a>(paypointReference, ReplacePaypointAddressesRequest { ... }) -> WithRawResponseTask&lt;PaypointAddressSetEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Replaces all of a location's own addresses with the `addresses` you
send. Send an empty array to remove them all. Sending the same set
again changes nothing.

A location can have from 0 to 5 addresses, with at most one of each
type, and each address must be complete. A location can't have a
`legal` address, because the legal address belongs to the business.

Changing the location's `physical` address changes the address
Payabli uses for the location, including on printed checks and for
payouts. If the location's business is deactivated, the request
returns `409`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.ReplacePaypointAddressesAsync(
    "019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3",
    new ReplacePaypointAddressesRequest
    {
        Addresses = new List<PaypointAddressRequest>()
        {
            new PaypointAddressRequest
            {
                Type = PaypointAddressType.Physical,
                Location = BusinessAddressLocation.Retail,
                AddressLine1 = "88 Greenwich St",
                CityLocality = "New York",
                StateProvince = "NY",
                PostalCode = "10006",
                Country = "US",
            },
            new PaypointAddressRequest
            {
                Type = PaypointAddressType.Mailing,
                AddressLine1 = "PO Box 1234",
                CityLocality = "New York",
                StateProvince = "NY",
                PostalCode = "10008",
                Country = "US",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointReference:** `string` — The paypoint reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ReplacePaypointAddressesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Paypoints.<a href="/src/PayabliApi/Paypoints/PaypointsClient.cs">DeletePaypointAddressesAsync</a>(paypointReference) -> WithRawResponseTask&lt;PaypointAddressSetEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes all of a location's own addresses. The location then uses the
business's legal address. If the location's business is deactivated,
the request returns `409`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Paypoints.DeletePaypointAddressesAsync("019ff3a8-2c41-7b0e-9d52-6e1f0c84a7b3");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointReference:** `string` — The paypoint reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations
<details><summary><code>client.Organizations.<a href="/src/PayabliApi/Organizations/OrganizationsClient.cs">ListOrganizationsAsync</a>(ListOrganizationsOrganizationsRequest { ... }) -> WithRawResponseTask&lt;ListPaypointsEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists organizations with optional filtering and pagination. Only
organizations are returned. Other paypoints never appear in this list.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.ListOrganizationsAsync(
    new ListOrganizationsOrganizationsRequest
    {
        BusinessReference = "6e2b9d14-7a3c-4f58-b1e6-0c9d3a5f8e27",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationsOrganizationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/PayabliApi/Organizations/OrganizationsClient.cs">CreateOrganizationAsync</a>(OneOf&lt;CreateOrganizationWithInlineBusiness, CreateOrganizationWithBusinessReference, CreateOrganizationAllFields&gt; { ... }) -> WithRawResponseTask&lt;PaypointCreatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates an organization. Provide exactly one of `business` (to create
the business inline, recommended) or `businessReference` (an existing
business). In intelligent boarding, an organization is a kind of paypoint, so the
request takes the paypoint create fields except `paypointType`. Payabli
sets the organization type itself. An organization isn't underwritten,
so only the fields needed to create the records are required. New
organizations start in `pending`. If you don't set
`parentPaypointReference`, the organization nests under the
organization your credential belongs to. Returns `409` if an
organization with the same `externalId` already exists.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.CreateOrganizationAsync(
    new CreateOrganizationWithInlineBusiness
    {
        DoingBusinessAs = "PropertyManager Pro",
        Description = "Property management software partner",
        Website = "https://example.com",
        CustomerServicePhone = "3055551212",
        CustomerServiceEmail = "support@example.com",
        Timezone = "America/New_York",
        ExternalId = "pmp-org-001",
        Business = new CreateBusinessRequest
        {
            LegalName = "PropertyManager Pro LLC",
            LegalStructure = CreateBusinessRequestLegalStructure.Llc,
            ExternalId = "pmp-biz-001",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OneOf<CreateOrganizationWithInlineBusiness, CreateOrganizationWithBusinessReference, CreateOrganizationAllFields>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/PayabliApi/Organizations/OrganizationsClient.cs">GetOrganizationAsync</a>(organizationReference) -> WithRawResponseTask&lt;PaypointDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves an organization by reference.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.GetOrganizationAsync("a8806f02-23b3-4f6d-bba3-42e1b94326ea");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationReference:** `string` — The organization reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/PayabliApi/Organizations/OrganizationsClient.cs">UpdateOrganizationAsync</a>(organizationReference, UpdateOrganizationRequest { ... }) -> WithRawResponseTask&lt;PaypointUpdatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to an organization. Send only the fields you want to change. You can't change an organization's type. If you send `paypointType`, the request ignores it and doesn't return an error.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.UpdateOrganizationAsync(
    "a8806f02-23b3-4f6d-bba3-42e1b94326ea",
    new UpdateOrganizationRequest { Description = "Updated description" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationReference:** `string` — The organization reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Payment methods
<details><summary><code>client.PaymentMethods.<a href="/src/PayabliApi/PaymentMethods/PaymentMethodsClient.cs">ListPaymentMethodsAsync</a>(ListPaymentMethodsPaymentMethodsRequest { ... }) -> WithRawResponseTask&lt;ListPaymentMethodsEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists payment methods with optional filtering and pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethods.ListPaymentMethodsAsync(
    new ListPaymentMethodsPaymentMethodsRequest { Limit = 1, Page = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPaymentMethodsPaymentMethodsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethods.<a href="/src/PayabliApi/PaymentMethods/PaymentMethodsClient.cs">CreatePaymentMethodsAsync</a>(CreatePaymentMethodsRequest { ... }) -> WithRawResponseTask&lt;PaymentMethodsCreatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates one or more payment methods for an entity in a single call.
Set each payment method's `accountOwner` to the entity it belongs to.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethods.CreatePaymentMethodsAsync(
    new CreatePaymentMethodsRequest
    {
        Data = new List<CreatePaymentMethodRequest>()
        {
            new CreatePaymentMethodRequest
            {
                Type = CreatePaymentMethodRequestType.BankAccount,
                AccountOwner = "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
                OwnerType = PaymentMethodOwnerType.Business,
                AccountType = "checking",
                AccountNumber = "123456789",
                RoutingNumber = "021000021",
                Nickname = "Operating account",
                FinancialInstitution = "Bank of Example",
                Usage = new List<PaymentMethodUsage>()
                {
                    PaymentMethodUsage.Deposits,
                    PaymentMethodUsage.Billing,
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePaymentMethodsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethods.<a href="/src/PayabliApi/PaymentMethods/PaymentMethodsClient.cs">GetPaymentMethodAsync</a>(paymentMethodReference) -> WithRawResponseTask&lt;PaymentMethodDetailEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a payment method by reference. Sensitive fields such as the account and routing numbers are masked.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethods.GetPaymentMethodAsync("019ff142-454b-7721-96a3-c8628b9d568f");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paymentMethodReference:** `string` — The payment method reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethods.<a href="/src/PayabliApi/PaymentMethods/PaymentMethodsClient.cs">DeactivatePaymentMethodAsync</a>(paymentMethodReference) -> WithRawResponseTask&lt;PaymentMethodDeactivatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deactivates a payment method. This is a soft delete: the payment
method moves to `INACTIVE` and the record is kept.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethods.DeactivatePaymentMethodAsync("019ff142-454b-7721-96a3-c8628b9d568f");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paymentMethodReference:** `string` — The payment method reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PaymentMethods.<a href="/src/PayabliApi/PaymentMethods/PaymentMethodsClient.cs">UpdatePaymentMethodAsync</a>(paymentMethodReference, UpdatePaymentMethodRequest { ... }) -> WithRawResponseTask&lt;PaymentMethodUpdatedEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a payment method. Send only the fields you
want to change. Only payment methods in `PENDING` status can be updated.
Once a payment method is active, change it through the bank account
change process instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PaymentMethods.UpdatePaymentMethodAsync(
    "019ff142-454b-7721-96a3-c8628b9d568f",
    new UpdatePaymentMethodRequest
    {
        Nickname = "Primary operating account",
        Usage = new List<PaymentMethodUsage>()
        {
            PaymentMethodUsage.Deposits,
            PaymentMethodUsage.Billing,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paymentMethodReference:** `string` — The payment method reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePaymentMethodRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Boarding templates
<details><summary><code>client.BoardingTemplates.<a href="/src/PayabliApi/BoardingTemplates/BoardingTemplatesClient.cs">ListTemplatesAsync</a>(ListTemplatesBoardingTemplatesRequest { ... }) -> WithRawResponseTask&lt;ListTemplatesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the boarding templates an organization owns, plus templates
inherited from ancestor organizations. Scope the listing with the
required `orgId` query parameter. You can filter by `status`, `name`,
`slug`, `orgName`, and `inherited`, and page through results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BoardingTemplates.ListTemplatesAsync(
    new ListTemplatesBoardingTemplatesRequest { OrgId = 900123 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListTemplatesBoardingTemplatesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.BoardingTemplates.<a href="/src/PayabliApi/BoardingTemplates/BoardingTemplatesClient.cs">GetTemplateAsync</a>(uuid) -> WithRawResponseTask&lt;Template&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a boarding template by UUID, including its current content version.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BoardingTemplates.GetTemplateAsync("019ff129-d393-7761-9a31-e5afe85b4081");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The template's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.BoardingTemplates.<a href="/src/PayabliApi/BoardingTemplates/BoardingTemplatesClient.cs">ArchiveTemplateAsync</a>(uuid) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Archives a boarding template by UUID. Archiving is a soft delete: the
template stays readable with `status: archived`, so archiving an
already-archived template returns `409`, not another success. Unknown
templates return `404`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BoardingTemplates.ArchiveTemplateAsync("019ff129-d393-7761-9a31-e5afe85b4081");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The template's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.BoardingTemplates.<a href="/src/PayabliApi/BoardingTemplates/BoardingTemplatesClient.cs">GetTemplateVersionAsync</a>(uuid, versionUuid) -> WithRawResponseTask&lt;TemplateVersion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a specific immutable content version of a template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BoardingTemplates.GetTemplateVersionAsync(
    "019ff129-d393-7761-9a31-e5afe85b4081",
    "019ff129-d396-74c4-86da-ae3d082d7ef9"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The template's UUID.
    
</dd>
</dl>

<dl>
<dd>

**versionUuid:** `string` — The version's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Applications
<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ListApplicationsAsync</a>(ListApplicationsApplicationsRequest { ... }) -> WithRawResponseTask&lt;ListApplicationsEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists boarding applications with pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ListApplicationsAsync(new ListApplicationsApplicationsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListApplicationsApplicationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">CreateApplicationAsync</a>(CreateApplicationRequest { ... }) -> WithRawResponseTask&lt;ApplicationEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a boarding application for a business. The business must
already have a paypoint. New applications start in `draft`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.CreateApplicationAsync(
    new CreateApplicationRequest
    {
        BusinessReference = "019fed1a-3d6e-75d3-a81e-cba3874b0a55",
        ExternalId = "APP-2025-0417",
        Tags = new List<string>() { "priority" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateApplicationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">GetApplicationAsync</a>(requestsReference) -> WithRawResponseTask&lt;ApplicationEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a boarding application by reference.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.GetApplicationAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">UpdateApplicationAsync</a>(requestsReference, UpdateApplicationRequest { ... }) -> WithRawResponseTask&lt;ApplicationEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Applies a partial update to a boarding application. Send only the fields you want to change.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.UpdateApplicationAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c",
    new UpdateApplicationRequest
    {
        ExternalId = "APP-2025-0417-REV2",
        Tags = new List<string>() { "priority", "expedited" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateApplicationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ValidateApplicationAsync</a>(requestsReference) -> WithRawResponseTask&lt;ValidationResultEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Checks whether the records linked to an application (the business, its people, and its payment methods) include everything the application's requested services need. The response lists any missing or invalid fields by section. Validation doesn't change the application, and it doesn't return a validation token. The request has no body.

One owner on the application must be the signer, flagged with `isSigner` on their business link. If no one is flagged, the `people` section returns a `missingFields` entry with `field` set to `people.isSigner`, `label` set to `Signer`, and `reason` set to `required — choose the person who signs the application`. The signer rule isn't reported when the application has no people.

The `people` section also checks ownership. At least one person must be the primary controller, flagged with `isPrimaryController`. If no one is, the entry has `field` set to `people.isPrimaryController`, `label` set to `Primary Controller`, and `reason` set to `required — at least one principal must be designated`. Unless the business's `legalStructure` is `government` or `non-profit`, at least one owner must have an `ownershipPercentage` of 25 or more. If no one does, the entry has `field` set to `people.ownershipPercentage`, `label` set to `Qualifying Owner`, and `reason` set to `at least one principal must have an ownership stake of 25% or more`.

Validation also reports required documents that have nothing uploaded. See [List application document requirements](/developers/api-reference/applications/list-application-document-requirements). The bank statement requirement appears in the `business` section, with `field` set to `documents.bankStatement`. A person document appears in the `people` section, with `field` set to `people.{personReference}.` followed by the requirement's `fieldPath`, such as `people.01a0014d-ce1a-7110-9bac-c4c59647a88d.person.documents.w9`. Submit doesn't enforce document requirements.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ValidateApplicationAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">SubmitApplicationAsync</a>(requestsReference, SubmitApplicationRequest { ... }) -> WithRawResponseTask&lt;TransitionResultEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Submits a draft application for review. Your integration (the applicant) calls this after the business, its people, payment methods, and services are in place. Verification then runs automatically.

The application must have a signer: an owner flagged with `isSigner` on their business link, or one you name in `signer.personReference`. Payabli records the signer's identity from their person record and business link, so update those before you submit. The `signer` object carries the signature details, and every submit needs `signer.signature` and `signer.signatureType`, even when you send `signer.signedDocumentReference`.

If `signer`, `signer.signature`, or `signer.signatureType` is missing or blank, the request fails with `400` and the error `VALIDATION_ERROR`. If the application has no signer, the request fails with `422` and the error `SIGNER_REQUIRED`. If `signer.personReference` names a person who isn't an owner, the request fails with `422` and the error `SIGNER_NOT_OWNER`. If the application isn't a draft, the request fails with `409` and the error `BIZ_004`, before any signer check. If `signer.reportedSignerIp` isn't a single valid IPv4 or IPv6 address, the request fails with `400` and the error `VALIDATION_ERROR`, and the application isn't submitted.

Submit doesn't check every rule that [validate](/developers/api-reference/applications/validate-an-application) reports, such as the primary controller and ownership rules. Validate the application and resolve its missing fields before you submit.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.SubmitApplicationAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c",
    new SubmitApplicationRequest
    {
        Signer = new SubmitSigner
        {
            PersonReference = "01a0014d-ce1a-7110-9bac-c4c59647a88d",
            Signature = "Marcus J Delgado",
            SignatureType = SignatureType.Type,
            Acceptance = true,
            PciAttestation = true,
            ReportedSignerIp = "203.0.113.7",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SubmitApplicationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ProvideDocumentsAsync</a>(requestsReference) -> WithRawResponseTask&lt;TransitionResultEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Marks the documents that Payabli requested during review as provided, when the application is in `pendingdocuments`. It returns the application to review. The request has no body.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ProvideDocumentsAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ProvideResponseAsync</a>(requestsReference) -> WithRawResponseTask&lt;TransitionResultEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Marks the information that Payabli requested during review as provided, when the application is in `pendingresponse`. It returns the application to review. The request has no body.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ProvideResponseAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">WithdrawApplicationAsync</a>(requestsReference, WithdrawApplicationRequest { ... }) -> WithRawResponseTask&lt;TransitionResultEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Withdraws a boarding application. The response returns the application's
new status and the actions now allowed on it.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.WithdrawApplicationAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c",
    new WithdrawApplicationRequest { Reason = "Duplicate application" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `WithdrawApplicationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">GetApplicationHistoryAsync</a>(requestsReference) -> WithRawResponseTask&lt;StatusHistoryEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the status transition history of a boarding application, oldest first. History records changes only. An approved application that fails enablement the same way on every attempt doesn't add entries, so use [enablement](/developers/api-reference/applications/get-application-enablement-progress) to follow that progress.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.GetApplicationHistoryAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">GetApplicationEnablementAsync</a>(requestsReference) -> WithRawResponseTask&lt;EnablementEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the progress of setting up an approved application's services with their processors. An application's status stays `approved` or `autoapproved` while this runs, and it moves to `activated` after every requested service is set up. Use this endpoint to see why an approved merchant isn't live yet.

Enablement doesn't send webhooks, so poll this endpoint to follow it. Until enablement starts, `state` and the other progress fields are `null`, and `services` is empty. That includes applications that are in `draft`, withdrawn, or in `error`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.GetApplicationEnablementAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ListApplicationDocumentRequirementsAsync</a>(requestsReference) -> WithRawResponseTask&lt;DocumentRequirementListEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the documents an application asks for, from its template and from Payabli business rules. For example, a business with an annual revenue of $1,000,000 or more needs bank statements. Each requirement gives the `fieldPath` and `subject` to send when you upload, the formats it accepts, how many documents it takes, and how many are uploaded so far.

A person requirement appears once for each owner of the business, with that owner's `personReference`. The list is empty when the application asks for no documents.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ListApplicationDocumentRequirementsAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">ListApplicationDocumentsAsync</a>(requestsReference) -> WithRawResponseTask&lt;ApplicationDocumentListEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the documents uploaded to an application. The list is empty when none are uploaded.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.ListApplicationDocumentsAsync("3f3caa7b-bdfe-4bf1-814b-30d54859247c");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">UploadApplicationDocumentAsync</a>(requestsReference, UploadApplicationDocumentRequest { ... }) -> WithRawResponseTask&lt;ApplicationDocumentEnvelope&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Uploads one document to an application as multipart form data. [List the application's document requirements](/developers/api-reference/applications/list-application-document-requirements) first. Send the requirement's `fieldPath`, one of its `subjectTypes` as `subject`, and, for a person requirement, its `personReference`.

The file can be up to 10 MB, in a format the requirement accepts. Payabli checks the file's content, not only its name. Each requirement takes up to `maxUploads` documents.

Uploading doesn't change the application's status. When underwriting requests documents, upload them, then call [provide documents](/developers/api-reference/applications/provide-application-documents) to return the application to review.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.UploadApplicationDocumentAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c",
    new UploadApplicationDocumentRequest
    {
        FieldPath = "documents.bankStatement",
        Subject = DocumentSubjectType.Business,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UploadApplicationDocumentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Applications.<a href="/src/PayabliApi/Applications/ApplicationsClient.cs">DeleteApplicationDocumentAsync</a>(requestsReference, documentReference) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes a document you uploaded from an application. Deleting doesn't change the application's status. A deleted document no longer counts toward its requirement, so you can upload a replacement. Deleting a document that's already deleted returns `404`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Applications.DeleteApplicationDocumentAsync(
    "3f3caa7b-bdfe-4bf1-814b-30d54859247c",
    "019ff1d7-6e14-7c8b-a2f5-91d3b7e04c62"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**requestsReference:** `string` — The application reference.
    
</dd>
</dl>

<dl>
<dd>

**documentReference:** `string` — The document reference, from the upload response or [List application documents](/developers/api-reference/applications/list-application-documents).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Boarding
<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">AddApplicationAsync</a>(OneOf&lt;ApplicationDataPayIn, ApplicationDataManaged, ApplicationDataOdp, ApplicationData&gt; { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Create an application](/developers/api-reference/applications/create-an-application) instead. One legacy call becomes several intelligent boarding calls, one for each record. See [Map legacy calls to new endpoints](/guides/pay-ops-developer-boarding-legacy-migrate#map-legacy-calls-to-new-endpoints).
</Warning>


Creates a boarding application in an organization. This endpoint requires an application API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.AddApplicationAsync(
    new ApplicationDataPayIn
    {
        Services = new ApplicationDataPayInServices
        {
            Ach = new AchSetup(),
            Card = new CardSetup
            {
                AcceptAmex = true,
                AcceptDiscover = true,
                AcceptMastercard = true,
                AcceptVisa = true,
            },
        },
        AnnualRevenue = 1000,
        AverageBillSize = "500",
        AverageMonthlyBill = "5650",
        Avgmonthly = 1000,
        Baddress = "123 Walnut Street",
        Baddress1 = "Suite 103",
        BankData = new List<Bank>()
        {
            new Bank
            {
                AccountNumber = "123123100",
                BankAccountFunction = 1,
                BankAccountHolderName = "Gruzya Adventure Outfitters LLC",
                BankAccountHolderType = BankAccountHolderType.Business,
                BankName = "Test Bank 1",
                Nickname = "Withdrawal Account",
                RoutingAccount = "123123123",
                TypeAccount = TypeAccount.Checking,
                AccountId = "123-456",
            },
            new Bank
            {
                AccountNumber = "123123200",
                BankAccountFunction = 0,
                BankAccountHolderName = "Gruzya Adventure Outfitters LLC",
                BankAccountHolderType = BankAccountHolderType.Business,
                BankName = "Test Bank 2",
                Nickname = "Deposit Account",
                RoutingAccount = "321321321",
                TypeAccount = TypeAccount.Checking,
                AccountId = "123-789",
            },
        },
        Bcity = "New Vegas",
        Bcountry = "US",
        Binperson = 60,
        Binphone = 20,
        Binweb = 20,
        Bstate = "FL",
        Bsummary = "Brick and mortar store that sells office supplies",
        Btype = OwnType.LimitedLiabilityCompany,
        Bzip = "33000",
        Contacts = new List<Contacts>()
        {
            new Contacts
            {
                ContactEmail = "herman@hermanscoatings.com",
                ContactName = "Herman Martinez",
                ContactPhone = "3055550000",
                ContactTitle = "Owner",
            },
        },
        CreditLimit = "creditLimit",
        DbaName = "Sunshine Gutters",
        Ein = "123456789",
        Faxnumber = "1234567890",
        Highticketamt = 1000,
        LegalName = "Sunshine Services, LLC",
        License = "2222222FFG",
        Licstate = "CA",
        Maddress = "123 Walnut Street",
        Maddress1 = "STE 900",
        Mcc = "7777",
        Mcity = "Johnson City",
        Mcountry = "US",
        Mstate = "TN",
        Mzip = "37615",
        OrgId = 900123,
        Ownership = new List<Owners>()
        {
            new Owners
            {
                Oaddress = "33 North St",
                Ocity = "Any City",
                Ocountry = "US",
                Odriverstate = "CA",
                Ostate = "CA",
                Ownerdob = "01/01/1990",
                Ownerdriver = "CA6677778",
                Owneremail = "test@email.com",
                Ownername = "John Smith",
                Ownerpercent = 100,
                Ownerphone1 = "555888111",
                Ownerphone2 = "555888111",
                Ownerssn = "123456789",
                Ownertitle = "CEO",
                Ozip = "55555",
            },
        },
        Phonenumber = "1234567890",
        ProcessingRegion = "US",
        RecipientEmail = "josephray@example.com",
        RecipientEmailNotification = true,
        Resumable = true,
        Signer = new SignerDataRequest
        {
            Address = "33 North St",
            Address1 = "STE 900",
            City = "Bristol",
            Country = "US",
            Dob = "01/01/1976",
            Email = "test@email.com",
            Name = "John Smith",
            Phone = "555888111",
            Ssn = "123456789",
            State = "TN",
            Zip = "55555",
            PciAttestation = true,
            SignedDocumentReference = "https://example.com/signed-document.pdf",
            AttestationDate = "04/20/2025",
            SignDate = "04/20/2025",
            AdditionalData = new Dictionary<string, string>()
            {
                { "deviceId", "499585-389fj484-3jcj8hj3" },
                { "session", "fifji4-fiu443-fn4843" },
                { "timeWithCompany", "6 Years" },
            },
        },
        Startdate = "01/01/1990",
        TaxFillName = "Sunshine LLC",
        TemplateId = 900022,
        Ticketamt = 1000,
        Website = "www.example.com",
        WhenCharged = Whencharged.WhenServiceProvided,
        WhenDelivered = Whendelivered.Over30Days,
        WhenProvided = Whenprovided.ThirtyDaysOrLess,
        WhenRefunded = Whenrefunded.ThirtyDaysOrLess,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OneOf<ApplicationDataPayIn, ApplicationDataManaged, ApplicationDataOdp, ApplicationData>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">UpdateApplicationAsync</a>(appId, ApplicationData { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Update the record that holds the data instead, such as [the business](/developers/api-reference/businesses/update-a-business) or [a person](/developers/api-reference/people/update-a-person). Use [Update an application](/developers/api-reference/applications/update-an-application) only for the application's own fields.
</Warning>


Updates a boarding application by ID. This endpoint requires an application API token.


If you send `ownership`, it replaces the application's owners. Include every owner, and set `primaryOwner` again on the primary owner, or the application loses its primary owner. If you leave `ownership` out, the owners don't change.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.UpdateApplicationAsync(352, new ApplicationData());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**appId:** `int` — Boarding application ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ApplicationData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">DeleteApplicationAsync</a>(appId) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Withdraw an application](/developers/api-reference/applications/withdraw-an-application) instead.
</Warning>


Deletes a boarding application by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.DeleteApplicationAsync(352);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**appId:** `int` — Boarding application ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetApplicationAsync</a>(appId) -> WithRawResponseTask&lt;ApplicationDetailsRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Get an application](/developers/api-reference/applications/get-an-application) instead.
</Warning>


Retrieves the details for a boarding application by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetApplicationAsync(352);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**appId:** `int` — Boarding application ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetApplicationByAuthAsync</a>(xId, RequestAppByAuth { ... }) -> WithRawResponseTask&lt;ApplicationQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Gets a boarding application by authentication information. This endpoint requires an `application` API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetApplicationByAuthAsync(
    "17E",
    new RequestAppByAuth { Email = "admin@email.com", ReferenceId = "129-219" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**xId:** `string` — The application ID in Hex format. Find this at the end of the boarding link URL returned in a call to api/Boarding/applink/{appId}/{mail2}. For example in:  `https://boarding-sandbox.payabli.com/boarding/externalapp/load/17E`, the xId is `17E`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RequestAppByAuth` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetByIdLinkApplicationAsync</a>(boardingLinkId) -> WithRawResponseTask&lt;BoardingLinkQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Retrieves details for a boarding link, by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetByIdLinkApplicationAsync(91);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**boardingLinkId:** `int` — The boarding link ID. You can find this at the end of the boarding link reference name. For example `https://boarding.payabli.com/boarding/app/myorgaccountname-00091`. The ID is `91`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetByTemplateIdLinkApplicationAsync</a>(templateId) -> WithRawResponseTask&lt;BoardingLinkQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Get details for a boarding link using the boarding template ID. This endpoint requires an application API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetByTemplateIdLinkApplicationAsync(900022);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateId:** `double` — The boarding template ID. You can find this at the end of the boarding template URL in the Payabli Portal. Example: `https://partner-sandbox.payabli.com/myorganization/boarding/edittemplate/80`. Here, the template ID is `80`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetExternalApplicationAsync</a>(appId, mail2, GetExternalApplicationRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponse00&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Retrieves a link and the verification code used to log into an existing boarding application. You can also use this endpoint to send a link and referenceId for an existing boarding application to an email address. The recipient can use the referenceId and email address to access and edit the application.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetExternalApplicationAsync(
    352,
    "mail2",
    new GetExternalApplicationRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**appId:** `int` — Boarding application ID.
    
</dd>
</dl>

<dl>
<dd>

**mail2:** `string` — Email address used to access the application. If `sendEmail` parameter is true, a link to the application is sent to this email address.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetExternalApplicationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetLinkApplicationAsync</a>(boardingLinkReference) -> WithRawResponseTask&lt;BoardingLinkQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Retrieves the details for a boarding link, by reference name. This endpoint requires an application API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetLinkApplicationAsync("myorgaccountname-00091");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**boardingLinkReference:** `string` — The boarding link reference name. You can find this at the end of the boarding link URL. For example `https://boarding.payabli.com/boarding/app/myorgaccountname-00091`
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">ListApplicationsAsync</a>(orgId, ListApplicationsRequest { ... }) -> WithRawResponseTask&lt;QueryBoardingAppsListResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [List applications](/developers/api-reference/applications/list-applications) instead.
</Warning>


Returns a list of boarding applications for an organization. Use filters to limit results. Include the `exportFormat` query parameter to return the results as a file instead of a JSON response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.ListApplicationsAsync(
    900123,
    new ListApplicationsRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListApplicationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">ListBoardingLinksAsync</a>(orgId, ListBoardingLinksRequest { ... }) -> WithRawResponseTask&lt;QueryBoardingLinksResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Return a list of boarding links for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.ListBoardingLinksAsync(
    900123,
    new ListBoardingLinksRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBoardingLinksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">AddServiceToPaypointFromAppAsync</a>(CreateApplicationFromPaypointRequest { ... }) -> WithRawResponseTask&lt;CreateApplicationFromPaypointResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Create an application](/developers/api-reference/applications/create-an-application) for a paypoint that's already boarded instead. See [Request more services with the API](/guides/pay-ops-developer-boarding-add-services).
</Warning>


Creates a new boarding application linked to an existing paypoint as part of the multi-product boarding flow. Use this endpoint to add new services to a paypoint without creating a duplicate record. The system copies eligible business, contact, banking, and address data from the paypoint to the new application based on 1:1 field matching. The merchant only needs to provide fields that are specific to the new service. See the [Multi-product boarding](/guides/pay-ops-developer-boarding-multi-product) guide for the full flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.AddServiceToPaypointFromAppAsync(
    new CreateApplicationFromPaypointRequest
    {
        PaypointId = 3040,
        TemplateId = 900022,
        RecipientEmail = "merchant@example.com",
        ReturnBoardingAccessInfoInLine = true,
        OnCreate = new List<string>() { "submitApplication" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateApplicationFromPaypointRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Boarding.<a href="/src/PayabliApi/Boarding/BoardingClient.cs">GetApplicationsByPaypointIdAsync</a>(paypointId) -> WithRawResponseTask&lt;QueryBoardingAppsListResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [List applications](/developers/api-reference/applications/list-applications) instead. It doesn't filter by paypoint.
</Warning>


Returns all boarding applications associated with a specific paypoint, including those created through the multi-product boarding flow. Use this endpoint to track underwriting progress across multiple service additions or to build reporting views. See the [Multi-product boarding](/guides/pay-ops-developer-boarding-multi-product) guide for the full flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Boarding.GetApplicationsByPaypointIdAsync(3040);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointId:** `long` — ID of the paypoint to retrieve applications for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Templates
<details><summary><code>client.Templates.<a href="/src/PayabliApi/Templates/TemplatesClient.cs">DeleteTemplateAsync</a>(templateId) -> WithRawResponseTask&lt;PayabliApiResponseTemplateId&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Archive a template](/developers/api-reference/boarding-templates/archive-a-template) instead.
</Warning>


Deletes a template by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Templates.DeleteTemplateAsync(900022);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateId:** `double` — The boarding template ID. You can find this at the end of the boarding template URL in the Payabli Portal. Example: `https://partner-sandbox.payabli.com/myorganization/boarding/edittemplate/80`. Here, the template ID is `80`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Templates.<a href="/src/PayabliApi/Templates/TemplatesClient.cs">GetlinkTemplateAsync</a>(templateId, ignoreEmpty) -> WithRawResponseTask&lt;BoardingLinkApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Intelligent boarding has no matching endpoint. Each application has its own hosted form link instead. See [Send merchants a boarding link](/guides/pay-ops-developer-boarding-legacy-migrate#send-merchants-a-boarding-link).
</Warning>


Generates a boarding link from a boarding template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Templates.GetlinkTemplateAsync(900022, true);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateId:** `double` — The boarding template ID. You can find this at the end of the boarding template URL in the Payabli Portal. Example: `https://partner-sandbox.payabli.com/myorganization/boarding/edittemplate/80`. Here, the template ID is `80`.
    
</dd>
</dl>

<dl>
<dd>

**ignoreEmpty:** `bool` — Ignore read-only and empty fields. Default is `false`. If `ignoreEmpty` = `false` and any field is empty, then the request returns a failure response. If `ignoreEmpty` = `true`, the request returns the boarding link name regardless of whether fields are empty.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Templates.<a href="/src/PayabliApi/Templates/TemplatesClient.cs">GetTemplateAsync</a>(templateId) -> WithRawResponseTask&lt;TemplateQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [Get a template](/developers/api-reference/boarding-templates/get-a-template) instead.
</Warning>


Retrieves a boarding template's details by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Templates.GetTemplateAsync(900022);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateId:** `double` — The boarding template ID. You can find this at the end of the boarding template URL in the Payabli Portal. Example: `https://partner-sandbox.payabli.com/myorganization/boarding/edittemplate/80`. Here, the template ID is `80`.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Templates.<a href="/src/PayabliApi/Templates/TemplatesClient.cs">ListTemplatesAsync</a>(orgId, ListTemplatesRequest { ... }) -> WithRawResponseTask&lt;TemplateQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [List templates](/developers/api-reference/boarding-templates/list-templates) instead.
</Warning>


Retrieves a list of boarding templates for an organization. Use filters to limit results. You can't make a request that includes filters from the API console in the documentation. The response won't be filtered. Instead, copy the request, remove `parameters=` and run the request in a different client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Templates.ListTemplatesAsync(
    900123,
    new ListTemplatesRequest
    {
        FromRecord = 251,
        LimitRecord = 0,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTemplatesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Export
<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportApplicationsAsync</a>(format, orgId, ExportApplicationsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  Legacy boarding is deprecated and will be sunset in Q2 2027. Use [List applications](/developers/api-reference/applications/list-applications) instead. It doesn't export files.
</Warning>

Export a list of boarding applications for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportApplicationsAsync(
    ExportFormat1.Csv,
    900123,
    new ExportApplicationsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportApplicationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchDetailsAsync</a>(format, entry, ExportBatchDetailsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List batch details](/developers/api-reference/query/get-list-of-batchdetails-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export batch details for a paypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchDetailsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportBatchDetailsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchDetailsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchDetailsOrgAsync</a>(format, orgId, ExportBatchDetailsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List batch details for org](/developers/api-reference/query/get-list-of-batchdetails-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Export batch details for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchDetailsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportBatchDetailsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchDetailsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchesAsync</a>(format, entry, ExportBatchesRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List batches for paypoint](/developers/api-reference/query/get-list-of-batches-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of batches for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchesAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportBatchesRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchesOrgAsync</a>(format, orgId, ExportBatchesOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List batches for org](/developers/api-reference/query/get-list-of-batches-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of batches for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchesOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportBatchesOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchesOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchesOutAsync</a>(format, entry, ExportBatchesOutRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List payout batches for paypoint](/developers/api-reference/query/get-list-of-moneyout-batches-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of money out batches for a paypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchesOutAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportBatchesOutRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchesOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBatchesOutOrgAsync</a>(format, orgId, ExportBatchesOutOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List payout batches for org](/developers/api-reference/query/get-list-of-moneyout-batches-for-an-org) with the `exportFormat` query parameter instead.
</Warning>

Export a list of money out batches for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBatchesOutOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportBatchesOutOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBatchesOutOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBillsAsync</a>(format, entry, ExportBillsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List bills by paypoint](/developers/api-reference/bill/get-list-of-bills-for-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of bills for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBillsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportBillsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBillsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportBillsOrgAsync</a>(format, orgId, ExportBillsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List bills by organization](/developers/api-reference/bill/get-list-of-bills-for-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of bills for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportBillsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportBillsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportBillsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportChargebacksAsync</a>(format, entry, ExportChargebacksRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List disputes by paypoint](/developers/api-reference/chargebacks/get-list-of-chargebacks-and-returned-transactions-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of chargebacks and ACH returns for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportChargebacksAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportChargebacksRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportChargebacksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportChargebacksOrgAsync</a>(format, orgId, ExportChargebacksOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List disputes by organization](/developers/api-reference/chargebacks/get-list-of-chargebacks-and-returned-transactions-for-an-org) with the `exportFormat` query parameter instead.
</Warning>

Export a list of chargebacks and ACH returns for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportChargebacksOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportChargebacksOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportChargebacksOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportCustomersAsync</a>(format, entry, ExportCustomersRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List customers by paypoint](/developers/api-reference/customer/get-list-of-customers-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of customers for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportCustomersAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportCustomersRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportCustomersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportCustomersOrgAsync</a>(format, orgId, ExportCustomersOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List customers by organization](/developers/api-reference/customer/get-list-of-customers-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Exports a list of customers for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportCustomersOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportCustomersOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportCustomersOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportInvoicesAsync</a>(format, entry, ExportInvoicesRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List invoices by paypoint](/developers/api-reference/invoice/get-list-of-invoices-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export list of invoices for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportInvoicesAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportInvoicesRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportInvoicesOrgAsync</a>(format, orgId, ExportInvoicesOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List invoices by organization](/developers/api-reference/invoice/get-list-of-invoices-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of invoices for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportInvoicesOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportInvoicesOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportInvoicesOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportOrganizationsAsync</a>(format, orgId, ExportOrganizationsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List suborganizations by organization](/developers/api-reference/organization/get-list-of-organizations-for-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of child organizations (suborganizations) for a parent organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportOrganizationsAsync(
    ExportFormat1.Csv,
    900123,
    new ExportOrganizationsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportOrganizationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportPayoutAsync</a>(format, entry, ExportPayoutRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List payouts by paypoint](/developers/api-reference/query/get-list-of-payouts-for-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of payouts and their statuses for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportPayoutAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportPayoutRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportPayoutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportPayoutOrgAsync</a>(format, orgId, ExportPayoutOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List payouts by org](/developers/api-reference/query/get-list-of-payouts-for-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of payouts and their details for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportPayoutOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportPayoutOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportPayoutOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportPaypointsAsync</a>(format, orgId, ExportPaypointsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List paypoints by organization](/developers/api-reference/paypoint/get-list-of-paypoints-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of paypoints in an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportPaypointsAsync(
    ExportFormat1.Csv,
    900123,
    new ExportPaypointsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportPaypointsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportSettlementsAsync</a>(format, entry, ExportSettlementsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List settled transactions for paypoint](/developers/api-reference/query/get-list-of-settled-transactions-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of settled transactions for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportSettlementsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportSettlementsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportSettlementsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportSettlementsOrgAsync</a>(format, orgId, ExportSettlementsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List settled transactions for org](/developers/api-reference/query/get-list-of-settled-transactions-for-an-org) with the `exportFormat` query parameter instead.
</Warning>

Export a list of settled transactions for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportSettlementsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportSettlementsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportSettlementsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportSubscriptionsAsync</a>(format, entry, ExportSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List subscriptions by paypoint](/developers/api-reference/subscription/get-list-of-subscriptions-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of subscriptions for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportSubscriptionsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportSubscriptionsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportSubscriptionsOrgAsync</a>(format, orgId, ExportSubscriptionsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List subscriptions by organization](/developers/api-reference/subscription/get-list-of-subscriptions-for-an-org) with the `exportFormat` query parameter instead.
</Warning>

Export a list of subscriptions for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportSubscriptionsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportSubscriptionsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportSubscriptionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportTransactionsAsync</a>(format, entry, ExportTransactionsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List transactions for paypoint](/developers/api-reference/query/get-list-of-transactions-for-an-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of transactions for an entrypoint in a file in XLSX or CSV format. Use filters to limit results. If you don't specify a date range in the request, the last two months of data are returned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportTransactionsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportTransactionsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportTransactionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportTransactionsOrgAsync</a>(format, orgId, ExportTransactionsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List transactions for org](/developers/api-reference/query/get-list-of-transactions-for-an-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of transactions for an org in a file in XLSX or CSV format. Use filters to limit results. If you don't specify a date range in the request, the last two months of data are returned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportTransactionsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportTransactionsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportTransactionsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportTransferDetailsAsync</a>(format, entry, transferId, ExportTransferDetailsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [Get transfer details](/developers/api-reference/query/get-list-of-transfer-details) with the `exportFormat` query parameter instead.
</Warning>

Export a list of transfer details for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportTransferDetailsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    4521,
    new ExportTransferDetailsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**transferId:** `long` — Transfer identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportTransferDetailsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportTransfersAsync</a>(entry, ExportTransfersRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List transfers](/developers/api-reference/query/get-list-of-transfers) with the `exportFormat` query parameter instead.
</Warning>

Get a list of transfers for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportTransfersAsync(
    "8cfec329267",
    new ExportTransfersRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
        SortBy = "desc(field_name)",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportTransfersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportVendorsAsync</a>(format, entry, ExportVendorsRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List vendors by paypoint](/developers/api-reference/vendor/get-list-of-vendors-for-entrypoint) with the `exportFormat` query parameter instead.
</Warning>

Export a list of vendors for an entrypoint. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportVendorsAsync(
    ExportFormat1.Csv,
    "8cfec329267",
    new ExportVendorsRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — The paypoint's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportVendorsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Export.<a href="/src/PayabliApi/Export/ExportClient.cs">ExportVendorsOrgAsync</a>(format, orgId, ExportVendorsOrgRequest { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
  This endpoint is deprecated. To export this data, use [List vendors by organization](/developers/api-reference/vendor/get-list-of-vendors-for-organization) with the `exportFormat` query parameter instead.
</Warning>

Export a list of vendors for an organization. Use filters to limit results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Export.ExportVendorsOrgAsync(
    ExportFormat1.Csv,
    900123,
    new ExportVendorsOrgRequest
    {
        ColumnsExport = "BatchDate:Batch_Date,PaypointName:Legal_name",
        FromRecord = 251,
        LimitRecord = 1000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**format:** `ExportFormat1` — Format for the export, either XLSX or CSV.
    
</dd>
</dl>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExportVendorsOrgRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization
<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">AddOrganizationAsync</a>(AddOrganizationRequest { ... }) -> WithRawResponseTask&lt;AddOrganizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates an organization under a parent organization. This is also referred to as a suborganization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.AddOrganizationAsync(
    new AddOrganizationRequest
    {
        IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA",
        BillingInfo = new Instrument
        {
            AchAccount = "123123123",
            AchRouting = "123123123",
            BillingAddress = "123 Walnut Street",
            BillingCity = "Johnson City",
            BillingCountry = "US",
            BillingState = "TN",
            BillingZip = "37615",
        },
        Contacts = new List<Contacts>()
        {
            new Contacts
            {
                ContactEmail = "herman@hermanscoatings.com",
                ContactName = "Herman Martinez",
                ContactPhone = "3055550000",
                ContactTitle = "Owner",
            },
        },
        HasBilling = true,
        HasResidual = true,
        OrgAddress = "123 Walnut Street",
        OrgCity = "Johnson City",
        OrgCountry = "US",
        OrgEntryName = "pilgrim-planner",
        OrgId = "900123",
        OrgLogo = new FileContent
        {
            FContent = "TXkgdGVzdCBmaWxlHJ==...",
            Filename = "my-doc.pdf",
            Ftype = FileContentFtype.Pdf,
            Furl = "https://mysite.com/my-doc.pdf",
        },
        OrgName = "Pilgrim Planner",
        OrgParentId = 900123,
        OrgState = "TN",
        OrgTimezone = -5,
        OrgType = 0,
        OrgWebsite = "www.pilgrimageplanner.com",
        OrgZip = "37615",
        ReplyToEmail = "email@example.com",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AddOrganizationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">EditOrganizationAsync</a>(orgIdPathParam, OrganizationData { ... }) -> WithRawResponseTask&lt;EditOrganizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an organization's details by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.EditOrganizationAsync(
    900123,
    new OrganizationData
    {
        Contacts = new List<Contacts>()
        {
            new Contacts
            {
                ContactEmail = "herman@hermanscoatings.com",
                ContactName = "Herman Martinez",
                ContactPhone = "3055550000",
                ContactTitle = "Owner",
            },
        },
        OrgAddress = "123 Walnut Street",
        OrgCity = "Johnson City",
        OrgCountry = "US",
        OrgEntryName = "pilgrim-planner",
        OrgId = "900123",
        OrgName = "Pilgrim Planner",
        OrgState = "TN",
        OrgTimezone = -5,
        OrgType = 0,
        OrgWebsite = "www.pilgrimageplanner.com",
        OrgZip = "37615",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgIdPathParam:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrganizationData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">DeleteOrganizationAsync</a>(orgId) -> WithRawResponseTask&lt;DeleteOrganizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete an organization by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.DeleteOrganizationAsync(900123);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">GetBasicOrganizationAsync</a>(entry) -> WithRawResponseTask&lt;GetBasicOrganizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an organization's basic information by entry name (entrypoint identifier).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.GetBasicOrganizationAsync("pilgrim-planner");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The organization's entry name (`OrgEntryName`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">GetBasicOrganizationByIdAsync</a>(orgId) -> WithRawResponseTask&lt;GetBasicOrganizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an organization's basic details by org ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.GetBasicOrganizationByIdAsync(900123);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">GetOrganizationAsync</a>(orgId) -> WithRawResponseTask&lt;OrganizationQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves details for an organization by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.GetOrganizationAsync(900123);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.<a href="/src/PayabliApi/Organization/OrganizationClient.cs">GetSettingsOrganizationAsync</a>(orgId) -> WithRawResponseTask&lt;SettingsQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves an organization's settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.GetSettingsOrganizationAsync(900123);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `int` — The numeric identifier for organization, assigned by Payabli.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Management
<details><summary><code>client.Management.<a href="/src/PayabliApi/Management/ManagementClient.cs">VerifyAccountDetailsAsync</a>(entry, VerifyAccountDetailsRequest { ... }) -> WithRawResponseTask&lt;VerifyAccountDetailsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Verifies a bank account and returns detailed verification results from the verification network, including bank name, account status, and response codes. Unlike a pass/fail verification, this endpoint returns granular data to support decision-making and troubleshooting.

When bank authentication is enabled for the paypoint's organization, the endpoint performs an identity verification check on the account holder. Otherwise, it performs an account existence check. When bank authentication is enabled, the `accountHolderType` and `holderName` fields are required.

Requires `inboundpayments_create` or `outboundpayments_create` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Management.VerifyAccountDetailsAsync(
    "8cfec329267",
    new VerifyAccountDetailsRequest
    {
        RoutingNumber = "122105278",
        AccountNumber = "0000000016",
        AccountType = "Checking",
        Country = "US",
        AccountHolderType = "personal",
        HolderName = "Jane Doe",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The paypoint's entry name identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `VerifyAccountDetailsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Statistic
<details><summary><code>client.Statistic.<a href="/src/PayabliApi/Statistic/StatisticClient.cs">BasicStatsAsync</a>(mode, freq, level, entryId, BasicStatsRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;StatBasicExtendedQueryRecord&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the basic statistics for an organization or a paypoint over a date range, grouped by a frequency. The response returns one row per time bucket. Counts and volumes cover approved transactions only and leave out declines. Volumes are net of fees.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Statistic.BasicStatsAsync(
    "custom",
    "m",
    2,
    1000000,
    new BasicStatsRequest { StartDate = "2025-11-01", EndDate = "2025-11-30" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mode:** `string` 

Mode for the request. Allowed values:

- `custom` - Allows you to set a custom date range
- `ytd` - Year To Date
- `mtd` - Month To Date
- `wtd` - Week To Date
- `today` - All current day
- `m12` - Last 12 months
- `d30` - Last 30 days
- `h24` - Last 24 hours
- `lasty` - Last Year
- `lastm` - Last Month
- `lastw` - Last Week
- `yesterday` - Last Day
    
</dd>
</dl>

<dl>
<dd>

**freq:** `string` 

Frequency to group series. Allowed values:

- `m` - monthly
- `w` - weekly
- `d` - daily
- `h` - hourly

For example, `w` groups the results by week.
    
</dd>
</dl>

<dl>
<dd>

**level:** `int` 

The entry level for the request:
  - 0 for Organization
  - 2 for Paypoint
    
</dd>
</dl>

<dl>
<dd>

**entryId:** `long` — Identifier in Payabli for the entity.
    
</dd>
</dl>

<dl>
<dd>

**request:** `BasicStatsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Statistic.<a href="/src/PayabliApi/Statistic/StatisticClient.cs">CustomerBasicStatsAsync</a>(mode, freq, customerId) -> WithRawResponseTask&lt;IEnumerable&lt;StatCustomerBasicQueryRecord&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the basic statistics for a customer over a date range, grouped by a frequency. This is a Pay In view: it counts the customer's approved transactions and returns one row per time bucket. Volume here is the gross amount, before fees.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Statistic.CustomerBasicStatsAsync("m12", "m", 4440);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mode:** `string` 

Mode for request. Allowed values:

- `ytd` - Year To Date
- `mtd` - Month To Date
- `wtd` - Week To Date
- `today` - All current day
- `m12` - Last 12 months
- `d30` - Last 30 days
- `h24` - Last 24 hours
- `lasty` - Last Year
- `lastm` - Last Month
- `lastw` - Last Week
- `yesterday` - Last Day
    
</dd>
</dl>

<dl>
<dd>

**freq:** `string` 

Frequency to group series. Allowed values:

- `m` - monthly
- `w` - weekly
- `d` - daily
- `h` - hourly

For example, `w` groups the results by week.
    
</dd>
</dl>

<dl>
<dd>

**customerId:** `int` — Payabli-generated customer ID. Maps to "Customer ID" column in the Payabli Portal.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Statistic.<a href="/src/PayabliApi/Statistic/StatisticClient.cs">SubStatsAsync</a>(interval, level, entryId) -> WithRawResponseTask&lt;IEnumerable&lt;SubscriptionStatsQueryRecord&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves subscription statistics for a paypoint or organization, bucketed by how soon active subscriptions are due to renew. This is a forward-looking forecast of upcoming renewals, not charges already taken. Request a single window with `interval`, or `all` to return every window in one call.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Statistic.SubStatsAsync("all", 2, 1000000);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**interval:** `string` 

Interval to get the data. Allowed values:

- `all` - all intervals
- `30` - 1-30 days
- `60` - 31-60 days
- `90` - 61-90 days
- `plus` - +90 days
    
</dd>
</dl>

<dl>
<dd>

**level:** `int` 

The entry level for the request:
  - 0 for Organization
  - 2 for Paypoint
    
</dd>
</dl>

<dl>
<dd>

**entryId:** `long` — Identifier in Payabli for the entity.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Statistic.<a href="/src/PayabliApi/Statistic/StatisticClient.cs">VendorBasicStatsAsync</a>(mode, freq, idVendor) -> WithRawResponseTask&lt;IEnumerable&lt;StatisticsVendorQueryRecord&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the basic statistics about a vendor over a date range, grouped by frequency. The response returns one row per time bucket, breaking the vendor's bills down by bill state (active, sent to approval, approved, in transit, paid, and so on). Volumes are net of fees.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Statistic.VendorBasicStatsAsync("ytd", "m", 1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mode:** `string` 

Mode for request. Allowed values:

- `ytd` - Year To Date
- `mtd` - Month To Date
- `wtd` - Week To Date
- `today` - All current day
- `m12` - Last 12 months
- `d30` - Last 30 days
- `h24` - Last 24 hours
- `lasty` - Last Year
- `lastm` - Last Month
- `lastw` - Last Week
- `yesterday` - Last Day
    
</dd>
</dl>

<dl>
<dd>

**freq:** `string` 

Frequency to group series. Allowed values:

- `m` - monthly
- `w` - weekly
- `d` - daily
- `h` - hourly

For example, `w` groups the results by week.
    
</dd>
</dl>

<dl>
<dd>

**idVendor:** `int` — Vendor ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Notification
<details><summary><code>client.Notification.<a href="/src/PayabliApi/Notification/NotificationClient.cs">AddNotificationAsync</a>(OneOf&lt;NotificationStandardRequest, NotificationReportRequest&gt; { ... }) -> WithRawResponseTask&lt;PayabliApiResponseNotifications&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new notification or autogenerated report.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notification.AddNotificationAsync(
    new NotificationStandardRequest
    {
        Content = new NotificationStandardRequestContent
        {
            EventType = NotificationStandardRequestContentEventType.Createdapplication,
        },
        Frequency = NotificationStandardRequestFrequency.Untilcancelled,
        Method = NotificationStandardRequestMethod.Web,
        OwnerId = 900123,
        OwnerType = 0,
        Status = 1,
        Target = "https://webhook.site/2871b8f8-edc7-441a-b376-98d8c8e33275",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OneOf<NotificationStandardRequest, NotificationReportRequest>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notification.<a href="/src/PayabliApi/Notification/NotificationClient.cs">GetNotificationAsync</a>(nId) -> WithRawResponseTask&lt;NotificationQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a single notification or autogenerated report's details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notification.GetNotificationAsync("1717");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nId:** `string` — Notification ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notification.<a href="/src/PayabliApi/Notification/NotificationClient.cs">UpdateNotificationAsync</a>(nId, OneOf&lt;NotificationStandardRequest, NotificationReportRequest&gt; { ... }) -> WithRawResponseTask&lt;PayabliApiResponseNotifications&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a notification or autogenerated report.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notification.UpdateNotificationAsync(
    "1717",
    new NotificationStandardRequest
    {
        Content = new NotificationStandardRequestContent
        {
            EventType = NotificationStandardRequestContentEventType.Approvedpayment,
        },
        Frequency = NotificationStandardRequestFrequency.Untilcancelled,
        Method = NotificationStandardRequestMethod.Email,
        OwnerId = 136,
        OwnerType = 0,
        Status = 1,
        Target = "newemail@email.com",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nId:** `string` — Notification ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `OneOf<NotificationStandardRequest, NotificationReportRequest>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notification.<a href="/src/PayabliApi/Notification/NotificationClient.cs">DeleteNotificationAsync</a>(nId) -> WithRawResponseTask&lt;PayabliApiResponseNotifications&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a single notification or autogenerated report.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notification.DeleteNotificationAsync("1717");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nId:** `string` — Notification ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Notification.<a href="/src/PayabliApi/Notification/NotificationClient.cs">GetReportFileAsync</a>(id) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a copy of a generated report by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Notification.GetReportFileAsync(1000000);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — Report ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## User
<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">AddUserAsync</a>(UserData { ... }) -> WithRawResponseTask&lt;AddUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to add a new user to an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.AddUserAsync(new UserData());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UserData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">GetUserAsync</a>(userId, GetUserRequest { ... }) -> WithRawResponseTask&lt;UserQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to retrieve information about a specific user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.GetUserAsync(1000000, new GetUserRequest { Entry = "8cfec329267" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `long` — The Payabli-generated `userId` value.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetUserRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">EditUserAsync</a>(userId, UserData { ... }) -> WithRawResponseTask&lt;PayabliApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to modify the details of a specific user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.EditUserAsync(1000000, new UserData());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `long` — User Identifier
    
</dd>
</dl>

<dl>
<dd>

**request:** `UserData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">DeleteUserAsync</a>(userId) -> WithRawResponseTask&lt;DeleteUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to delete a specific user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.DeleteUserAsync(1000000);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `long` — The Payabli-generated `userId` value.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">AuthUserAsync</a>(provider, UserAuthRequest { ... }) -> WithRawResponseTask&lt;PayabliApiResponseMfaBasic&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint requires an application API token.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.AuthUserAsync("provider", new UserAuthRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**provider:** `string` — Auth provider. Pass `null` to use the built-in provider.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UserAuthRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">AuthRefreshUserAsync</a>() -> WithRawResponseTask&lt;PayabliApiResponseUserMfa&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to refresh the authentication token for a user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.AuthRefreshUserAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">AuthResetUserAsync</a>(UserAuthResetRequest { ... }) -> WithRawResponseTask&lt;AuthResetUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to initiate a password reset for a user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.AuthResetUserAsync(new UserAuthResetRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UserAuthResetRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">ChangePswUserAsync</a>(UserAuthPswResetRequest { ... }) -> WithRawResponseTask&lt;ChangePswUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to change the password for a user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.ChangePswUserAsync(new UserAuthPswResetRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UserAuthPswResetRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">LogoutUserAsync</a>() -> WithRawResponseTask&lt;LogoutUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to log a user out from the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.LogoutUserAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">ValidateMfaUserAsync</a>(MfaValidationData { ... }) -> WithRawResponseTask&lt;PayabliApiResponseUserMfa&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to validate the multi-factor authentication (MFA) code for a user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.ValidateMfaUserAsync(new MfaValidationData());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MfaValidationData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">EditMfaUserAsync</a>(userId, MfaData { ... }) -> WithRawResponseTask&lt;EditMfaUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Use this endpoint to enable or disable multi-factor authentication (MFA) for a user within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.EditMfaUserAsync(1000000, new MfaData());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `long` — User Identifier
    
</dd>
</dl>

<dl>
<dd>

**request:** `MfaData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.User.<a href="/src/PayabliApi/User/UserClient.cs">ResendMfaCodeAsync</a>(usrname, entry, entryType) -> WithRawResponseTask&lt;PayabliApiResponseMfaBasic&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Resends the MFA code to the user via the selected MFA mode (email or SMS).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.User.ResendMfaCodeAsync("usrname", "8cfec329267", 1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**usrname:** `string` — 
    
</dd>
</dl>

<dl>
<dd>

**entry:** `string` — 
    
</dd>
</dl>

<dl>
<dd>

**entryType:** `int` — 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Vendor
<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">AddVendorAsync</a>(entry, VendorData { ... }) -> WithRawResponseTask&lt;PayabliApiResponseVendors&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a vendor in an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.AddVendorAsync(
    "8cfec329267",
    new VendorData
    {
        VendorNumber = "VEN-123",
        Name1 = "Herman's Coatings and Masonry",
        Name2 = "HCM Services",
        Ein = "12-3456789",
        Phone = "5555555555",
        Email = "example@email.com",
        Address1 = "123 Ocean Drive",
        Address2 = "Suite 400",
        City = "Miami",
        State = "FL",
        Zip = "33139",
        Country = "US",
        Mcc = "7777",
        LocationCode = "MIA123",
        Issue1099 = true,
        Contacts = new List<Contacts>()
        {
            new Contacts
            {
                ContactName = "Herman Martinez",
                ContactEmail = "example@email.com",
                ContactTitle = "Owner",
                ContactPhone = "3055550000",
            },
        },
        BillingData = new BillingData
        {
            Id = 123,
            BankName = "Country Bank",
            RoutingAccount = "123123123",
            AccountNumber = "123123123",
            TypeAccount = TypeAccount.Checking,
            BankAccountHolderName = "Gruzya Adventure Outfitters LLC",
            BankAccountHolderType = BankAccountHolderType.Business,
            BankAccountFunction = 0,
        },
        PaymentMethod = "managed",
        VendorStatus = 1,
        RemitAddress1 = "123 Walnut Street",
        RemitAddress2 = "Suite 900",
        RemitCity = "Miami",
        RemitState = "FL",
        RemitZip = "31113",
        RemitCountry = "US",
        PayeeName1 = "Herman Martinez",
        PayeeName2 = "Herman Coatings",
        CustomerVendorAccount = "A-37622",
        InternalReferenceId = 123,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — Entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `VendorData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">GetVendorAsync</a>(idVendor) -> WithRawResponseTask&lt;VendorQueryRecord&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a vendor's details, including enrichment status and payment acceptance info when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.GetVendorAsync(1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idVendor:** `int` — Vendor ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">EditVendorAsync</a>(idVendor, VendorData { ... }) -> WithRawResponseTask&lt;PayabliApiResponseVendors&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a vendor's information. Send only the fields you need to update.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.EditVendorAsync(1, new VendorData { Name1 = "Theodore's Janitorial" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idVendor:** `int` — Vendor ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `VendorData` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">DeleteVendorAsync</a>(idVendor) -> WithRawResponseTask&lt;PayabliApiResponseVendors&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a vendor.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.DeleteVendorAsync(1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idVendor:** `int` — Vendor ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">EnrichVendorAsync</a>(entry, VendorEnrichRequest { ... }) -> WithRawResponseTask&lt;VendorEnrichResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Triggers AI-powered vendor enrichment for an existing vendor. Runs one or more enrichment stages (invoice scan, web search) based on the `scope` parameter. Can automatically apply extracted payment acceptance info and vendor contact information to the vendor record, or return raw results for manual review. Contact Payabli to enable this feature.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.EnrichVendorAsync(
    "8cfec329267",
    new VendorEnrichRequest
    {
        VendorId = 456,
        Scope = new List<string>() { "invoice_scan" },
        ApplyEnrichmentData = false,
        FallbackMethod = "check",
        InvoiceFile = new FileContent
        {
            Ftype = FileContentFtype.Pdf,
            Filename = "invoice-2026-001.pdf",
            FContent = "<base64-encoded-pdf>",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — Entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `VendorEnrichRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">ScheduleEnrichmentCallAsync</a>(entry, ScheduleEnrichmentCallRequest { ... }) -> WithRawResponseTask&lt;VendorScheduleCallResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Schedules an AI outreach call to a vendor to collect their preferred payment method and contact email. This is the third enrichment stage. Calls are scheduled for the next business day at around 9 AM in the vendor's timezone, with retries on no-answer and a fallback payment method applied when retries are exhausted. This feature is opt-in at the org level. Contact your Payabli representative to enable it, provision a phone number, and discuss pricing.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.ScheduleEnrichmentCallAsync(
    "8cfec329267",
    new ScheduleEnrichmentCallRequest
    {
        VendorId = 456,
        Phone = "5555550200",
        EnrichmentId = "enrich-3890-a1b2c3d4",
        BillId = 54323,
        FallbackMethod = "check",
        MaxRetries = 3,
        Timezone = "America/New_York",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — Entrypoint identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ScheduleEnrichmentCallRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Vendor.<a href="/src/PayabliApi/Vendor/VendorClient.cs">GetEnrichmentCallStatusAsync</a>(idVendor) -> WithRawResponseTask&lt;VendorCallStatusResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the latest AI outreach call activity for a vendor. The response is a composite object with a `state` discriminator (`none`, `scheduled`, `successful`, or `failed`); the block that matches the current state is populated. When the vendor has no call activity, `state` is `none` and the response returns HTTP 200.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Vendor.GetEnrichmentCallStatusAsync(456);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idVendor:** `long` — ID of the vendor to read call status for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## GhostCard
<details><summary><code>client.GhostCard.<a href="/src/PayabliApi/GhostCard/GhostCardClient.cs">CreateGhostCardAsync</a>(entry, CreateGhostCardRequestBody { ... }) -> WithRawResponseTask&lt;CreateGhostCardResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a ghost card, a multi-use virtual debit card issued to a vendor for recurring or discretionary spend.

Unlike single-use virtual cards issued as part of a payout transaction, ghost cards aren't tied to a specific payout. They're issued directly to a vendor and can be reused up to a configurable number of times within the card's spending limits.

Only one ghost card can exist per vendor per paypoint. If the vendor already has an active or inactive card (a paused card is inactive), the request fails with error `7067`. To issue a new card to the same vendor, cancel the existing card first. Canceled and expired cards don't count toward this limit. See [Cancel ghost card](/developers/api-reference/cards/cancel-ghost-card).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.GhostCard.CreateGhostCardAsync(
    "8cfec329267",
    new CreateGhostCardRequestBody
    {
        VendorId = 456,
        ExpenseLimit = 500,
        Amount = 500,
        MaxNumberOfUses = 3,
        ExactAmount = false,
        ExpenseLimitPeriod = "monthly",
        BillingCycle = "monthly",
        BillingCycleDay = "1",
        DailyTransactionCount = 5,
        DailyAmountLimit = 200,
        TransactionAmountLimit = 100,
        Mcc = "5411",
        Tcc = "R",
        Misc1 = "PO-98765",
        Misc2 = "Dept-Finance",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateGhostCardRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.GhostCard.<a href="/src/PayabliApi/GhostCard/GhostCardClient.cs">DeleteGhostCardAsync</a>(cardToken) -> WithRawResponseTask&lt;DeleteGhostCardResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancels a ghost card. This is always a soft delete: Payabli keeps the card record, including its transaction history.

Canceling a ghost card frees the vendor's slot, so you can issue a new ghost card to the same vendor. A card canceled with this endpoint can't be used, reactivated, or canceled again.

Requires the `vcard_delete` permission.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.GhostCard.DeleteGhostCardAsync("gc_abc123def456");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**cardToken:** `string` — Token that identifies the ghost card to cancel. This is the `ReferenceId` returned when the card was created.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.GhostCard.<a href="/src/PayabliApi/GhostCard/GhostCardClient.cs">UpdateCardAsync</a>(entry, UpdateCardRequestBody { ... }) -> WithRawResponseTask&lt;PayabliApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the status of a virtual card or a ghost card under a paypoint. For a ghost card, use
this endpoint to pause (`Inactive`), unpause (`Active`), or cancel (`Cancelled`) the card.
The card must belong to the paypoint in `entry`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.GhostCard.UpdateCardAsync(
    "8cfec329267",
    new UpdateCardRequestBody { CardToken = "gc_abc123def456", Status = CardStatus.Inactive }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entry:** `string` — The entity's entrypoint identifier. [Learn more](/developers/api-reference/api-overview#entrypoint-vs-entry)
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCardRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## MoneyOut
<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">AuthorizeOutAsync</a>(RequestOutAuthorize { ... }) -> WithRawResponseTask&lt;AuthCapturePayoutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Authorizes a transaction for payout.

If you don't pass `autoCapture` with a value of `true`, authorized transactions aren't flagged for settlement until captured. Use the `referenceId` returned in the response to capture the transaction.

When `autoCapture` is `true`, Payabli captures the transaction asynchronously after authorization. The response confirms only that the transaction was authorized; it doesn't confirm that capture succeeded. To confirm capture, listen for the [`payout_transaction_approvedcaptured`](/developers/webhooks/payout-transaction-approved-captured) webhook event.

If a velocity fraud alert is triggered, the endpoint returns a `202` response with `responseCode` `9051`, and the authorization is held for risk review rather than rejected. If a risk policy blocks the transaction, the endpoint returns a `422` response with `responseCode` `9005`, a terminal rejection.

For check payouts, Payabli validates the remit (mailing) address at authorization. If the address fails deliverability validation, the endpoint returns a `422` response and doesn't charge the paypoint. Correct the address and re-authorize. Other payout rails (ACH, RTP, virtual card, wire, and managed payables) aren't affected.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.AuthorizeOutAsync(
    new RequestOutAuthorize
    {
        Body = new AuthorizePayoutBody
        {
            EntryPoint = "8cfec329267",
            AutoCapture = true,
            InvoiceData = new List<RequestOutAuthorizeInvoiceData>()
            {
                new RequestOutAuthorizeInvoiceData { BillId = 54323 },
            },
            OrderDescription = "Window Painting",
            PaymentDetails = new RequestOutAuthorizePaymentDetails
            {
                TotalAmount = 47,
                Unbundled = false,
            },
            PaymentMethod = new AuthorizePaymentMethod { Method = "managed" },
            VendorData = new RequestOutAuthorizeVendorData { VendorNumber = "VEN-123" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestOutAuthorize` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">CancelAllOutAsync</a>(IEnumerable&lt;string&gt; { ... }) -> WithRawResponseTask&lt;CaptureAllOutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancels an array of payout transactions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.CancelAllOutAsync(new List<string>() { "129-230", "129-219" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">CancelOutGetAsync</a>(referenceId) -> WithRawResponseTask&lt;PayabliApiResponse0000&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancel a payout transaction by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.CancelOutGetAsync("129-219");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**referenceId:** `string` — The ID for the payout transaction.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">CancelOutDeleteAsync</a>(referenceId) -> WithRawResponseTask&lt;PayabliApiResponse0000&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancel a payout transaction by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.CancelOutDeleteAsync("129-219");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**referenceId:** `string` — The ID for the payout transaction.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">CaptureAllOutAsync</a>(CaptureAllOutRequest { ... }) -> WithRawResponseTask&lt;CaptureAllOutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Captures an array of authorized payout transactions for settlement. The maximum number of transactions that can be captured in a single request is 500.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.CaptureAllOutAsync(
    new CaptureAllOutRequest
    {
        Body = new List<string>() { "129-230", "129-219" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CaptureAllOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">CaptureOutAsync</a>(referenceId, CaptureOutRequest { ... }) -> WithRawResponseTask&lt;AuthCapturePayoutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Captures a single authorized payout transaction by ID. If the transaction was authorized with `autoCapture` set to `true`, you don't need to call this endpoint to capture the transaction for processing.

If a velocity fraud alert is triggered, the endpoint returns a `202` response with `responseCode` `9051`, and the capture is held for risk review rather than rejected. If a risk policy blocks the transaction, the endpoint returns a `422` response with `responseCode` `9005`, a terminal rejection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.CaptureOutAsync("129-219", new CaptureOutRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**referenceId:** `string` — The ID for the payout transaction.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CaptureOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">PayoutAsync</a>(PayoutRequest { ... }) -> WithRawResponseTask&lt;AuthCapturePayoutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Authorizes a payout and captures it in the same request, returning the capture result. Use this endpoint when you need the capture outcome synchronously: it does the same work as calling `POST /MoneyOut/authorize` followed by `GET /MoneyOut/capture/{referenceId}`, in a single call.

Risk and fraud review runs at both the authorize and capture stages, exactly as it does for the two-call flow.

Payabli ignores the `autoCapture` field in the request body, since this endpoint always captures inline.

If the capture fails, the payout stays authorized. Retry the capture with `GET /MoneyOut/capture/{referenceId}` using the `referenceId` from the error response rather than resubmitting, which would create a second payout. See the [Manage payouts guide](/guides/pay-out-developer-payouts-manage#authorize-and-capture-in-one-call) for details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.PayoutAsync(
    new PayoutRequest
    {
        Body = new AuthorizePayoutBody
        {
            EntryPoint = "8cfec329267",
            InvoiceData = new List<RequestOutAuthorizeInvoiceData>()
            {
                new RequestOutAuthorizeInvoiceData { BillId = 54323 },
            },
            OrderDescription = "Window Painting",
            PaymentDetails = new RequestOutAuthorizePaymentDetails { TotalAmount = 47 },
            PaymentMethod = new AuthorizePaymentMethod { Method = "managed" },
            VendorData = new RequestOutAuthorizeVendorData { VendorNumber = "VEN-123" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayoutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">PayoutDetailsAsync</a>(transId) -> WithRawResponseTask&lt;BillDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns details for a processed money out transaction.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.PayoutDetailsAsync("45-as456777hhhhhhhhhh77777777-324");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — ReferenceId for the transaction (PaymentId).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">VCardGetAsync</a>(cardToken) -> WithRawResponseTask&lt;VCardGetResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves vCard details for a single card in an entrypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.VCardGetAsync("20230403315245421165");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**cardToken:** `string` — ID for a virtual card.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">RenewVCardAsync</a>(cardToken, RenewVCardRequest { ... }) -> WithRawResponseTask&lt;RenewVCardResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Renews an expired or expiring virtual card by extending its expiration date to a future month.

The card must be a virtual card that hasn't been fully used. The new expiration date must be in `MM-YYYY` or `MM/YYYY` format and no more than 2 years and 363 days in the future. The card expires on the last day of the month you specify.

On success, `referenceId` holds the renewed card's token (the card processor may issue a new token). The response reuses the standard payout result object, so the payment-transaction fields it carries don't apply to renewal and always return `null`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.RenewVCardAsync(
    "20231206142225226104",
    new RenewVCardRequest { ExpirationDate = "12-2027" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**cardToken:** `string` — ID for the virtual card to renew.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RenewVCardRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">SendVCardLinkAsync</a>(SendVCardLinkRequest { ... }) -> WithRawResponseTask&lt;OperationResult&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a virtual card link via email to the vendor associated with the `transId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.SendVCardLinkAsync(
    new SendVCardLinkRequest { TransId = "01K33Z6YQZ6GD5QVKZ856MJBSC" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SendVCardLinkRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">GetCheckImageAsync</a>(assetName) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the image of a check associated with a processed transaction.
The check image is returned in the response body as a base64-encoded string.
The check image is only available for payouts that have been processed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.GetCheckImageAsync("check133832686289732320_01JKBNZ5P32JPTZY8XXXX000000.pdf");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**assetName:** `string` 

Name of the check asset to retrieve. This is returned as `filename` in the `CheckData` object
in the response when you make a GET request to `/MoneyOut/details/{transId}`.
```
    "CheckData": {
      "ftype": "PDF",
      "filename": "check133832686289732320_01JKBNZ5P32JPTZY8XXXX000000.pdf",
      "furl": "",
      "fContent": ""
  }
```
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">UpdateCheckPaymentStatusAsync</a>(transId, checkPaymentStatus) -> WithRawResponseTask&lt;PayabliApiResponse00Responsedatanonobject&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the status of a processed check payment transaction. This endpoint handles the status transition, updates related bills, creates audit events, and triggers notifications.

The transaction must meet all of the following criteria:
- **Status**: Must be in Processing or Processed status.
- **Payment method**: Must be a check payment method.

### Allowed status values

| Value | Status | Description |
|-------|--------|-------------|
| `0` | Cancelled/Voided | Cancels the check transaction. Reverts associated bills to their previous state (Approved or Active), creates a "Cancelled" event, or a "Cancelled - stop payment" event when Payabli places a stop payment on the check, and sends a `payout_transaction_voidedcancelled` notification if the notification is enabled. |
| `5` | Paid | Marks the check transaction as paid. Updates associated bills to "Paid" status, creates "Paid" events, and sends a `payout_transaction_paid` notification if the notification is enabled. |
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.UpdateCheckPaymentStatusAsync("TRANS123456", AllowedCheckPaymentStatus.Paid);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**transId:** `string` — The Payabli transaction ID for the check payment.
    
</dd>
</dl>

<dl>
<dd>

**checkPaymentStatus:** `AllowedCheckPaymentStatus` — The new status to apply to the check transaction. To mark a check as `Paid`, send 5. To mark a check as `Cancelled`, send 0.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">GetNextCheckNumberAsync</a>(paypointId, accountId) -> WithRawResponseTask&lt;NextCheckNumberResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a suggested check number for the next check payout from a paypoint's funding account. Payabli suggests the highest check number on the account's check payouts plus one, or `1` if the account has no check history. Canceled check payouts don't count toward the highest number.


Use the suggested value with the `checkNumber` field when you reissue a check, or when you create a new check payout.


Errors return HTTP `400`: `3005` when the paypoint ID is invalid or inactive, and `3758` when the account ID isn't valid for the paypoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.GetNextCheckNumberAsync(3040, "123-456");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointId:** `long` — The ID of the paypoint that owns the funding account.
    
</dd>
</dl>

<dl>
<dd>

**accountId:** `string` — The `accountId` of the bank account linked to the paypoint's check service, such as `123-456`. Find it in the paypoint's bank account details (`BankData`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MoneyOut.<a href="/src/PayabliApi/MoneyOut/MoneyOutClient.cs">ReissueOutAsync</a>(ReissueOutRequest { ... }) -> WithRawResponseTask&lt;ReissuePayoutResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Reissues a payout transaction with a new payment method. This creates a new transaction linked to the original and marks the original transaction as reissued.

Whether the original transaction can be reissued depends on its payment method: an ACH payout only after it's **Returned**, a check only when **Processed**, and a virtual card only when **Processing** or **Processed** and the vendor hasn't used the card. Wire and RTP payouts can't be reissued. Check that the payout's `allowedActions` includes `reissue` before calling this endpoint. The payment method in the request body is used directly. The endpoint doesn't fall back to vendor-managed payment methods.

The new transaction goes through the standard authorize-and-capture flow automatically. Both the original and new transactions are linked through their event histories for audit purposes.

The reissue request doesn't accept a service fee. Payabli always charges the fee configured in the paypoint's ACH payout pricing, even when the pricing allows fee overrides. The new transaction keeps the original payout's total amount. The vendor receives that amount minus the configured fee.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MoneyOut.ReissueOutAsync(
    new ReissueOutRequest
    {
        TransId = "129-219",
        PaymentMethod = new ReissuePaymentMethod
        {
            Method = "ach",
            AchAccount = "9876543210",
            AchAccountType = "savings",
            AchRouting = "021000021",
            AchHolder = "Acme Corp",
            AchHolderType = AchHolderType.Business,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ReissueOutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Funding
<details><summary><code>client.Funding.<a href="/src/PayabliApi/Funding/FundingClient.cs">DepositFundsAsync</a>(DepositFundsRequest { ... }) -> WithRawResponseTask&lt;DepositFundsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deposits funds into a paypoint's available payout balance. Deposited funds enter a pending state and aren't available for instant payouts until confirmed through FBO reconciliation.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Funding.DepositFundsAsync(
    new DepositFundsRequest
    {
        Amount = 1500,
        Entrypoint = "48acde49",
        AccountId = "333",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DepositFundsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Wallet
<details><summary><code>client.Wallet.<a href="/src/PayabliApi/Wallet/WalletClient.cs">ConfigureApplePayOrganizationAsync</a>(ConfigureOrganizationRequestApplePay { ... }) -> WithRawResponseTask&lt;ConfigureApplePayOrganizationApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure and activate Apple Pay for a Payabli organization
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Wallet.ConfigureApplePayOrganizationAsync(
    new ConfigureOrganizationRequestApplePay
    {
        Cascade = true,
        IsEnabled = true,
        OrgId = 900123,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ConfigureOrganizationRequestApplePay` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Wallet.<a href="/src/PayabliApi/Wallet/WalletClient.cs">ConfigureApplePayPaypointAsync</a>(ConfigurePaypointRequestApplePay { ... }) -> WithRawResponseTask&lt;ConfigureApplePaypointApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure and activate Apple Pay for a Payabli paypoint
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Wallet.ConfigureApplePayPaypointAsync(
    new ConfigurePaypointRequestApplePay { Entry = "8cfec329267", IsEnabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ConfigurePaypointRequestApplePay` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Wallet.<a href="/src/PayabliApi/Wallet/WalletClient.cs">ConfigureGooglePayOrganizationAsync</a>(ConfigureOrganizationRequestGooglePay { ... }) -> WithRawResponseTask&lt;ConfigureApplePayOrganizationApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure and activate Google Pay for a Payabli organization
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Wallet.ConfigureGooglePayOrganizationAsync(
    new ConfigureOrganizationRequestGooglePay
    {
        Cascade = true,
        IsEnabled = true,
        OrgId = 900123,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ConfigureOrganizationRequestGooglePay` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Wallet.<a href="/src/PayabliApi/Wallet/WalletClient.cs">ConfigureGooglePayPaypointAsync</a>(ConfigurePaypointRequestGooglePay { ... }) -> WithRawResponseTask&lt;ConfigureGooglePaypointApiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure and activate Google Pay for a Payabli paypoint
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Wallet.ConfigureGooglePayPaypointAsync(
    new ConfigurePaypointRequestGooglePay { Entry = "8cfec329267", IsEnabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ConfigurePaypointRequestGooglePay` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PayoutSubscription
<details><summary><code>client.PayoutSubscription.<a href="/src/PayabliApi/PayoutSubscription/PayoutSubscriptionClient.cs">CreatePayoutSubscriptionAsync</a>(RequestPayoutSchedule { ... }) -> WithRawResponseTask&lt;AddPayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a payout subscription to automatically send payouts to a vendor on a recurring schedule. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for a step-by-step guide. Temporary API tokens can't call this endpoint, and a request made with one returns HTTP `401` with response code `9001`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayoutSubscription.CreatePayoutSubscriptionAsync(
    new RequestPayoutSchedule
    {
        EntryPoint = "8cfec329267",
        PaymentMethod = new AuthorizePaymentMethod
        {
            Method = "ach",
            AchHolder = "Herman Coatings",
            AchRouting = "021000021",
            AchAccount = "3453445666",
            AchAccountType = "checking",
        },
        PaymentDetails = new PayoutPaymentDetail
        {
            TotalAmount = 500,
            ServiceFee = 0,
            Currency = "USD",
        },
        VendorData = new RequestOutAuthorizeVendorData { VendorId = 456 },
        BillData = new List<BillPayOutDataRequest>()
        {
            new BillPayOutDataRequest
            {
                InvoiceNumber = "INV-2345",
                NetAmount = "500",
                InvoiceDate = new DateOnly(2027, 8, 1),
                DueDate = new DateOnly(2027, 8, 15),
            },
        },
        ScheduleDetails = new PayoutScheduleDetail
        {
            StartDate = "01/01/2027",
            EndDate = "12/31/2027",
            Frequency = Frequency.Monthly,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RequestPayoutSchedule` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayoutSubscription.<a href="/src/PayabliApi/PayoutSubscription/PayoutSubscriptionClient.cs">GetPayoutSubscriptionAsync</a>(id) -> WithRawResponseTask&lt;GetPayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a single payout subscription's details. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for more information. With a public API token or a temporary token, personal fields return `null`. See [API tokens](/developers/api-tokens#personal-data-and-public-or-temporary-tokens).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayoutSubscription.GetPayoutSubscriptionAsync(42);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — The payout subscription ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayoutSubscription.<a href="/src/PayabliApi/PayoutSubscription/PayoutSubscriptionClient.cs">UpdatePayoutSubscriptionAsync</a>(id, UpdatePayoutSubscriptionBody { ... }) -> WithRawResponseTask&lt;UpdatePayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a payout subscription's details. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for more information. Temporary API tokens can't call this endpoint, and a request made with one returns HTTP `401` with response code `9001`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayoutSubscription.UpdatePayoutSubscriptionAsync(
    42,
    new UpdatePayoutSubscriptionBody { SetPause = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — The payout subscription ID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePayoutSubscriptionBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayoutSubscription.<a href="/src/PayabliApi/PayoutSubscription/PayoutSubscriptionClient.cs">DeletePayoutSubscriptionAsync</a>(id) -> WithRawResponseTask&lt;DeletePayoutSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a payout subscription and prevents future payouts. See [Manage payout subscriptions](/guides/pay-out-developer-payout-subscriptions-manage) for more information. Temporary API tokens can't call this endpoint, and a request made with one returns HTTP `401` with response code `9001`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayoutSubscription.DeletePayoutSubscriptionAsync(42);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — The payout subscription ID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ChargeBacks
<details><summary><code>client.ChargeBacks.<a href="/src/PayabliApi/ChargeBacks/ChargeBacksClient.cs">AddResponseAsync</a>(id, ResponseChargeBack { ... }) -> WithRawResponseTask&lt;AddResponseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add a response to a chargeback or ACH return.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeBacks.AddResponseAsync(
    1000000,
    new ResponseChargeBack { IdempotencyKey = "6B29FC40-CA47-1067-B31D-00DD010662DA" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — ID of the chargeback or return record.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ResponseChargeBack` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeBacks.<a href="/src/PayabliApi/ChargeBacks/ChargeBacksClient.cs">GetChargebackAsync</a>(id) -> WithRawResponseTask&lt;ChargebackQueryRecords&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a chargeback record and its details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeBacks.GetChargebackAsync(1000000);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — ID of the chargeback or return record. This is returned as `chargebackID` in the [ReceivedChargeBack](/developers/webhooks/payops-chargeback-received) and [ReceivedAchReturn](/developers/webhooks/payops-ach-return-received) webhook notifications.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeBacks.<a href="/src/PayabliApi/ChargeBacks/ChargeBacksClient.cs">GetChargebackAttachmentAsync</a>(id, fileName) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a chargeback attachment file by its file name.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeBacks.GetChargebackAttachmentAsync(1000000, "fileName");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `long` — The ID of chargeback or return record.
    
</dd>
</dl>

<dl>
<dd>

**fileName:** `string` — The chargeback attachment's file name.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Case Management
<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">ValidateBankAccountChangeAsync</a>(paypointId, ValidateBankAccountChangeRequest { ... }) -> WithRawResponseTask&lt;PreCreationValidationResult&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Validates a bank account change for a paypoint without creating a case.
Runs the same checks the create endpoint runs, and returns blocking
conditions and warnings. Blocking conditions prevent creation; warnings
don't.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.ValidateBankAccountChangeAsync(
    3040,
    new ValidateBankAccountChangeRequest
    {
        RoutingNumber = "123456789",
        AccountNumber = "987654321",
        AccountType = "checking",
        BankAccountHolderType = "business",
        BankAccountFunction = CaseManagementBankAccountFunction.Deposits,
        Services = new BankAccountServices
        {
            MoneyIn = new List<CaseManagementMoneyInService>() { CaseManagementMoneyInService.Ach },
            MoneyOut = new List<CaseManagementMoneyOutService>()
            {
                CaseManagementMoneyOutService.Ach,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointId:** `long` — The paypoint's numeric identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ValidateBankAccountChangeRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">CreateBankAccountChangeAsync</a>(paypointId, CreateBankAccountChangeCaseRequest { ... }) -> WithRawResponseTask&lt;CaseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a bank-account-change case for a paypoint. The account and
routing numbers are validated and tokenized before the case is saved —
the raw numbers are never stored or returned. The account holder name is
taken from the paypoint's legal name. On success the case is created in
`Submitted` and asynchronous verification starts.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.CreateBankAccountChangeAsync(
    3040,
    new CreateBankAccountChangeCaseRequest
    {
        Nickname = "Main Settlement Account",
        BankName = "First National Bank",
        RoutingNumber = "123456789",
        AccountNumber = "987654321",
        AccountType = "checking",
        BankAccountHolderType = "business",
        BankAccountFunction = CaseManagementBankAccountFunction.Deposits,
        Services = new BankAccountServices
        {
            MoneyIn = new List<CaseManagementMoneyInService>() { CaseManagementMoneyInService.Ach },
            MoneyOut = new List<CaseManagementMoneyOutService>()
            {
                CaseManagementMoneyOutService.Ach,
            },
        },
        Default = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**paypointId:** `long` — The paypoint's numeric identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateBankAccountChangeCaseRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">GetCaseAsync</a>(uuid) -> WithRawResponseTask&lt;CaseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a case by its UUID, including its current state, parameters,
state history, verification metadata, and attachments.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.GetCaseAsync("9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The case's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">ListCasesAsync</a>(organizationId, ListCasesCaseManagementRequest { ... }) -> WithRawResponseTask&lt;CaseListResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists cases for an organization, climbing the platform org hierarchy.
Supports pagination and sorting through query parameters, and filtering
through repeatable `parameters[field(op)]=value` query parameters (for
example `parameters[state(in)]=Assigned|PendingReview`). Filterable
fields include `state`, `caseType`, `paypointId`, `createdAt`,
`updatedAt`, `scheduleFor`, and `createdBy`.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.ListCasesAsync(
    900123,
    new ListCasesCaseManagementRequest { FromRecord = 0, LimitRecord = 20 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `long` — The organization's numeric identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListCasesCaseManagementRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">ListMessagesAsync</a>(caseUuid, ListMessagesCaseManagementRequest { ... }) -> WithRawResponseTask&lt;MessagePage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the notes on a case, ordered oldest to newest. Cursor-paginated.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.ListMessagesAsync(
    "9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70",
    new ListMessagesCaseManagementRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListMessagesCaseManagementRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">PostMessageAsync</a>(caseUuid, PostCaseMessageRequest { ... }) -> WithRawResponseTask&lt;PostedMessage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds a note to a case.

Available to both Platform and Enterprise Partners.

This endpoint is in development and not yet available for API use. To
add a note for now, use Case Management in the
[Payabli Portal](/guides/pay-ops-portal-bank-account-changes-manage).
To read existing notes on a case, use
[List case notes](/developers/api-reference/caseManagement/list-case-notes).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.PostMessageAsync(
    "9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70",
    new PostCaseMessageRequest
    {
        Content = "Reviewed supporting documents; account ownership confirmed.",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PostCaseMessageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">ListTransitionsAsync</a>(uuid) -> WithRawResponseTask&lt;AvailableTransitionsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the review actions currently available on a case. The list is
empty when no user action is available (for example while the case is
mid-automation).

Available to both Platform and Enterprise Partners, though only
Enterprise Partners can fire the returned actions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.ListTransitionsAsync("9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The case's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">TransitionAsync</a>(uuid, TransitionCaseRequest { ... }) -> WithRawResponseTask&lt;CaseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Fires a review action on a case, such as `Approve`, `Deny`, `Escalate`,
or `RequestReview`. Assigning a case uses the dedicated assign endpoint,
not this one. Firing an action that isn't valid for the case's current
state returns `409`.

Available to Enterprise Partners only.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.TransitionAsync(
    "9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70",
    new TransitionCaseRequest
    {
        Trigger = CaseTrigger.Approve,
        Reason = "Account ownership confirmed with the merchant by phone.",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `TransitionCaseRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">AssignCaseAsync</a>(uuid, AssignCaseRequest { ... }) -> WithRawResponseTask&lt;CaseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assigns a case to a reviewer.

Available to Enterprise Partners only.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.AssignCaseAsync(
    "9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70",
    new AssignCaseRequest { AssigneeId = 4238, Reason = "Routing to the risk team for review." }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**uuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssignCaseRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">ListAttachmentsAsync</a>(caseUuid) -> WithRawResponseTask&lt;IEnumerable&lt;AttachmentResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the files attached to a case.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.ListAttachmentsAsync("9c2b7e14-3a5f-4d21-b8e0-1f6a4c9d2e70");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">UploadAttachmentAsync</a>(caseUuid, UploadAttachmentCaseManagementRequest { ... }) -> WithRawResponseTask&lt;AttachmentResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Uploads a file to a case as multipart form data. The maximum size is
25 MiB, and the content type must be an allowed type such as PDF, PNG,
JPEG, CSV, XLSX, DOCX, or plain text.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.UploadAttachmentAsync(
    "caseUuid",
    new UploadAttachmentCaseManagementRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UploadAttachmentCaseManagementRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">GetAttachmentAsync</a>(caseUuid, attachmentId) -> WithRawResponseTask&lt;Stream&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Streams the file content of an attachment.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.GetAttachmentAsync("caseUuid", "attachmentId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**attachmentId:** `string` — The attachment's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CaseManagement.<a href="/src/PayabliApi/CaseManagement/CaseManagementClient.cs">DeleteAttachmentAsync</a>(caseUuid, attachmentId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes an attachment from a case.

Available to both Platform and Enterprise Partners.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CaseManagement.DeleteAttachmentAsync("caseUuid", "attachmentId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**caseUuid:** `string` — The case's UUID.
    
</dd>
</dl>

<dl>
<dd>

**attachmentId:** `string` — The attachment's UUID.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Billing
<details><summary><code>client.Billing.<a href="/src/PayabliApi/Billing/BillingClient.cs">ListProfilesAsync</a>(orgId, ListBillingProfilesRequest { ... }) -> WithRawResponseTask&lt;BillingProfileQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns every billing profile that belongs to an organization. This is
the data behind the Profile Library table in the Payabli Portal.

Requires a token with the `billing_profile_read` permission; a token
without it gets `403 Forbidden`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListProfilesAsync(
    900123,
    new ListBillingProfilesRequest { LimitRecord = 20, FromRecord = 0 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**orgId:** `long` — The organization's numeric identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListBillingProfilesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/PayabliApi/Billing/BillingClient.cs">GetProfileAsync</a>(serviceGroup, entityType, entityId) -> WithRawResponseTask&lt;BillingProfileResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the billing profile currently assigned to an entity, including
its billable events and fee schedules. Use it to read the pricing terms
in effect for an organization, paypoint, template, or application.

Requires a token with the `billing_profile_read` permission and access
to the requested entity; otherwise the call gets `403 Forbidden`.

If the entity exists but has no profile assigned, the call returns
`404 Not Found`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetProfileAsync(
    GetProfileBillingRequestServiceGroup.PayIn,
    GetProfileBillingRequestEntityType.Organization,
    900123
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceGroup:** `GetProfileBillingRequestServiceGroup` 

The billing vertical. Only `PayIn` and `PayOut` are accepted; any
other value returns `400 Bad Request`.
    
</dd>
</dl>

<dl>
<dd>

**entityType:** `GetProfileBillingRequestEntityType` 

The owning entity type: `Organization`, `Paypoint`, `Template`, or
`Application`.
    
</dd>
</dl>

<dl>
<dd>

**entityId:** `long` — The numeric identifier of the entity.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

