
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;

[TestFixture]
public class PaymentTests
{
    private RestClient client;
    private string accessToken = "";

    private const string BaseUrl = "http://localhost:5100";

    private readonly JsonSerializerOptions jsonOptions =
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

    // =====================================
    // SETUP - Initialize Client and Login
    // =====================================

    [SetUp]
    public async Task Setup()
    {
        client = new RestClient(BaseUrl);

        // Call Login API
        var loginRequest = new RestRequest(
            "/api/login", Method.Post);

        loginRequest.AddJsonBody(new
        {
            Username = "testuser",
            Password = "password123"
        });

        var loginResponse =
            await client.ExecuteAsync(loginRequest);

        Assert.That(loginResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK),
            "Login API failed");

        // Extract token dynamically
        var loginData =
            JsonSerializer.Deserialize<LoginResponse>(
                loginResponse.Content!,
                jsonOptions);

        Assert.That(loginData, Is.Not.Null);
        Assert.That(loginData!.AccessToken,
            Is.Not.Null.And.Not.Empty);

        accessToken = loginData.AccessToken;

        Console.WriteLine(
            "Access token retrieved successfully");
    }

    // =====================================
    // REUSABLE BEARER TOKEN HELPER
    // =====================================

    private void AddBearerToken(RestRequest request)
    {
        request.AddHeader(
            "Authorization",
            $"Bearer {accessToken}");
    }

    // =====================================
    // 1. LOGIN - VALID CREDENTIALS
    // =====================================

    [Test]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        var request = new RestRequest(
            "/api/login", Method.Post);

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
        var request = new RestRequest(
            "/api/login", Method.Post);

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
    // 3. POSITIVE TEST - CREATE PAYMENT
    // =====================================

    [Test]
    public async Task CreatePayment_ShouldReturnSuccess()
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(response.Content, Does.Contain("Success"));
    }

    // =====================================
    // 4. POSITIVE TEST - GET PAYMENT
    // =====================================

    [Test]
    public async Task GetPayment_ShouldReturnSuccess()
    {
        var postRequest = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(postRequest);

        postRequest.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        });

        var postResponse =
            await client.ExecuteAsync(postRequest);

        Assert.That(postResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        using var json =
            JsonDocument.Parse(postResponse.Content!);

        int paymentId =
            json.RootElement.GetProperty("id").GetInt32();

        var getRequest = new RestRequest(
            $"/api/payments/{paymentId}", Method.Get);

        AddBearerToken(getRequest);

        var getResponse =
            await client.ExecuteAsync(getRequest);

        Assert.That(getResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        Assert.That(getResponse.Content, Does.Contain("Success"));
    }

    // =====================================
    // 5. DATA-DRIVEN POSITIVE TESTING
    // =====================================

    [TestCase(100)]
    [TestCase(500)]
    [TestCase(1000)]
    public async Task CreatePayment_WithValidAmount_ShouldReturnSuccess(
        decimal amount)
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = amount
        });

        var response = await client.ExecuteAsync(request);

        Console.WriteLine("Testing Amount: " + amount);
        Console.WriteLine("Status Code: " + response.StatusCode);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));
    }

    // =====================================
    // 6. DATA-DRIVEN NEGATIVE TESTING
    // =====================================

    [TestCase(0)]
    [TestCase(-100)]
    [TestCase(-500)]
    [TestCase(-1000)]
    public async Task CreatePayment_WithInvalidAmount_ShouldReturnBadRequest(
        decimal amount)
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = amount
        });

        var response = await client.ExecuteAsync(request);

        Console.WriteLine("Testing Invalid Amount: " + amount);
        Console.WriteLine("Status Code: " + response.StatusCode);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 7. INVALID PAYMENT ID
    // =====================================

    [Test]
    public async Task GetPayment_WithInvalidId_ShouldReturnNotFound()
    {
        var request = new RestRequest(
            "/api/payments/999999", Method.Get);

        AddBearerToken(request);

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    // =====================================
    // 8. MISSING FROM ACCOUNT
    // =====================================

    [Test]
    public async Task CreatePayment_WithMissingFromAccount_ShouldReturnBadRequest()
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "",
            ToAccount = "789012",
            Amount = 500
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 9. MISSING TO ACCOUNT
    // =====================================

    [Test]
    public async Task CreatePayment_WithMissingToAccount_ShouldReturnBadRequest()
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "",
            Amount = 500
        });

        var response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // =====================================
    // 10. JSON RESPONSE VALIDATION
    // =====================================

    [Test]
    public async Task CreatePayment_ShouldValidateJsonResponse()
    {
        var request = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(request);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        });

        var response = await client.ExecuteAsync(request);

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
        var postRequest = new RestRequest(
            "/api/payments", Method.Post);

        AddBearerToken(postRequest);

        postRequest.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 750
        });

        var postResponse =
            await client.ExecuteAsync(postRequest);

        Assert.That(postResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        // Step 2: Extract payment response
        var createdPayment =
            JsonSerializer.Deserialize<PaymentResponse>(
                postResponse.Content!, jsonOptions);

        Assert.That(createdPayment, Is.Not.Null);

        int paymentId = createdPayment!.Id;

        Console.WriteLine("Generated Payment ID: " + paymentId);

        // Step 3: Use dynamic ID in GET request
        var getRequest = new RestRequest(
            $"/api/payments/{paymentId}", Method.Get);

        AddBearerToken(getRequest);

        var getResponse =
            await client.ExecuteAsync(getRequest);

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
        var request = new RestRequest(
            "/api/payments/1", Method.Get);

        // Intentionally no token

        var response = await client.ExecuteAsync(request);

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
        var request = new RestRequest(
            "/api/payments", Method.Post);

        request.AddJsonBody(new
        {
            FromAccount = "123456",
            ToAccount = "789012",
            Amount = 500
        });

        // Intentionally no token

        var response = await client.ExecuteAsync(request);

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

    // =====================================
    // CLEANUP
    // =====================================

    [TearDown]
    public void Cleanup()
    {
        client?.Dispose();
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
