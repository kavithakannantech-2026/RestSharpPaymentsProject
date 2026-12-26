
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;

[TestFixture]
public class PaymentTests : BaseTest
{
    private readonly JsonSerializerOptions jsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    // =====================================
    // 1. LOGIN - VALID CREDENTIALS
    // =====================================

    [Test]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        var request = new RestRequest("/api/login", Method.Post);

        request.AddJsonBody(new
        {
            Username = "testuser",
            Password = "password123"
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var loginData =
            JsonSerializer.Deserialize<LoginResponse>(
                response.Content!, jsonOptions);

        Assert.That(loginData, Is.Not.Null);
        Assert.That(loginData!.AccessToken, Is.Not.Empty);
        Assert.That(loginData.TokenType, Is.EqualTo("Bearer"));
    }

    // =====================================
    // 2. LOGIN - INVALID CREDENTIALS
    // =====================================

    [Test]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        var request = new RestRequest("/api/login", Method.Post);

        request.AddJsonBody(new
        {
            Username = "wronguser",
            Password = "wrongpassword"
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    // =====================================
    // 3. CREATE PAYMENT
    // =====================================

    [Test]
    public async Task CreatePayment_ShouldReturnSuccess()
    {
        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        };

        var response = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(response.Content, Does.Contain("Success"));
    }

    // =====================================
    // 4. GET PAYMENT
    // =====================================

    [Test]
    public async Task GetPayment_ShouldReturnSuccess()
    {
        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        };

        var postResponse = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(postResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var payment =
            JsonSerializer.Deserialize<PaymentResponse>(
                postResponse.Content!, jsonOptions);

        Assert.That(payment, Is.Not.Null);

        var getResponse = await apiClient.GetAsync(
            $"/api/payments/{payment!.Id}");

        Assert.That(getResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(getResponse.Content, Does.Contain("Success"));
    }

    // =====================================
    // 5. DATA-DRIVEN POSITIVE TESTING
    // DATA READ FROM JSON
    // =====================================

    [TestCaseSource(typeof(PaymentDataSource),
        nameof(PaymentDataSource.ValidPayments))]
    public async Task CreatePayment_WithValidData(
        PaymentTestData payment)
    {
        TestContext.Out.WriteLine(
            $"Testing valid amount: {payment.Amount}");

        var response = await apiClient.PostAsync(
            "/api/payments", payment);

        TestContext.Out.WriteLine(
            $"Status Code: {response.StatusCode}");

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var result =
            JsonSerializer.Deserialize<PaymentResponse>(
                response.Content!, jsonOptions);

        Assert.That(result, Is.Not.Null);

        Assert.That(result!.FromAccount,
            Is.EqualTo(payment.FromAccount));

        Assert.That(result.ToAccount,
            Is.EqualTo(payment.ToAccount));

        Assert.That(result.Amount,
            Is.EqualTo(payment.Amount));

        Assert.That(result.Status,
            Is.EqualTo("Success"));
    }

    // =====================================
    // 6. DATA-DRIVEN NEGATIVE TESTING
    // DATA READ FROM JSON
    // =====================================

    [TestCaseSource(typeof(PaymentDataSource),
        nameof(PaymentDataSource.InvalidPayments))]
    public async Task CreatePayment_WithInvalidData(
        PaymentTestData payment)
    {
        TestContext.Out.WriteLine(
            $"Testing invalid amount: {payment.Amount}");

        var response = await apiClient.PostAsync(
            "/api/payments", payment);

        TestContext.Out.WriteLine(
            $"Status Code: {response.StatusCode}");

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 7. INVALID PAYMENT ID
    // =====================================

    [Test]
    public async Task GetPayment_WithInvalidId_ShouldReturnNotFound()
    {
        var response = await apiClient.GetAsync(
            "/api/payments/999999");

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    // =====================================
    // 8. MISSING FROM ACCOUNT
    // =====================================

    [Test]
    public async Task CreatePayment_WithMissingFromAccount_ShouldReturnBadRequest()
    {
        var paymentRequest = new
        {
            FromAccount = "",
            ToAccount = "789012",
            Amount = 500
        };

        var response = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 9. MISSING TO ACCOUNT
    // =====================================

    [Test]
    public async Task CreatePayment_WithMissingToAccount_ShouldReturnBadRequest()
    {
        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "",
            Amount = 500
        };

        var response = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 10. JSON RESPONSE VALIDATION
    // =====================================

    [Test]
    public async Task CreatePayment_ShouldValidateJsonResponse()
    {
        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        };

        var response = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var payment =
            JsonSerializer.Deserialize<PaymentResponse>(
                response.Content!, jsonOptions);

        Assert.That(payment, Is.Not.Null);
        Assert.That(payment!.Id, Is.GreaterThan(0));
        Assert.That(payment.FromAccount, Is.EqualTo("123456"));
        Assert.That(payment.ToAccount, Is.EqualTo("789012"));
        Assert.That(payment.Amount, Is.EqualTo(500));
        Assert.That(payment.Status, Is.EqualTo("Success"));
    }

    // =====================================
    // 11. POST TO GET API CHAINING
    // =====================================

    [Test]
    public async Task CreatePayment_ThenGetPayment_ShouldReturnSameDetails()
    {
        // Step 1: Create payment

        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 750
        };

        var postResponse = await apiClient.PostAsync(
            "/api/payments", paymentRequest);

        Assert.That(postResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        // Step 2: Extract payment response

        var createdPayment =
            JsonSerializer.Deserialize<PaymentResponse>(
                postResponse.Content!, jsonOptions);

        Assert.That(createdPayment, Is.Not.Null);

        int paymentId = createdPayment!.Id;

        TestContext.Out.WriteLine(
            "Generated Payment ID: " + paymentId);

        // Step 3: GET using dynamic payment ID

        var getResponse = await apiClient.GetAsync(
            $"/api/payments/{paymentId}");

        Assert.That(getResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        // Step 4: Deserialize GET response

        var retrievedPayment =
            JsonSerializer.Deserialize<PaymentResponse>(
                getResponse.Content!, jsonOptions);

        // Step 5: Validate response fields

        Assert.That(retrievedPayment, Is.Not.Null);

        Assert.That(retrievedPayment!.Id,
            Is.EqualTo(createdPayment.Id));

        Assert.That(retrievedPayment.FromAccount,
            Is.EqualTo(createdPayment.FromAccount));

        Assert.That(retrievedPayment.ToAccount,
            Is.EqualTo(createdPayment.ToAccount));

        Assert.That(retrievedPayment.Amount,
            Is.EqualTo(createdPayment.Amount));

        Assert.That(retrievedPayment.Status,
            Is.EqualTo(createdPayment.Status));
    }

    // =====================================
    // 12. GET - MISSING TOKEN
    // =====================================

    [Test]
    public async Task GetPayment_WithoutToken_ShouldReturnUnauthorized()
    {
        var response = await apiClient.GetAsync(
            "/api/payments/1", false);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    // =====================================
    // 13. GET - INVALID TOKEN
    // =====================================

    [Test]
    public async Task GetPayment_WithInvalidToken_ShouldReturnUnauthorized()
    {
        var request = new RestRequest(
            "/api/payments/1", Method.Get);

        request.AddHeader(
            "Authorization",
            "Bearer wrong-token");

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    // =====================================
    // 14. POST - MISSING TOKEN
    // =====================================

    [Test]
    public async Task CreatePayment_WithoutToken_ShouldReturnUnauthorized()
    {
        var paymentRequest = new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        };

        var response = await apiClient.PostAsync(
            "/api/payments", paymentRequest, false);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    // =====================================
    // 15. POST - INVALID TOKEN
    // =====================================

    [Test]
    public async Task CreatePayment_WithInvalidToken_ShouldReturnUnauthorized()
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        request.AddHeader(
            "Authorization",
            "Bearer wrong-token");

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }
}

// =====================================
// LOGIN RESPONSE MODEL
// =====================================

public class LoginResponse
{
    public string AccessToken { get; set; } = "";

    public string TokenType { get; set; } = "";
}

// =====================================
// PAYMENT RESPONSE MODEL
// =====================================

public class PaymentResponse
{
    public int Id { get; set; }

    public string FromAccount { get; set; } = "";

    public string ToAccount { get; set; } = "";

    public decimal Amount { get; set; }

    public string Status { get; set; } = "";
}
