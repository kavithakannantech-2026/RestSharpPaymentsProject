
var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI services
builder.Services.AddOpenApi();

var app = builder.Build();

// Enable OpenAPI in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Demo token for local learning only
const string validToken = "test-token-123";

// In-memory payment storage
var payments = new List<Payment>();

// =====================================
// LOGIN API - Generate Access Token
// =====================================

app.MapPost("/api/login", (LoginRequest request) =>
{
    // Validate username and password
    if (request.Username != "testuser" ||
        request.Password != "password123")
    {
        return Results.Unauthorized();
    }

    // Generate demo access token
    var token = "test-token-123";

    return Results.Ok(new
    {
        AccessToken = token,
        TokenType = "Bearer"
    });
});

// Auto-generate payment ID
var nextId = 1;


// =====================================
// POST API - Create Payment
// =====================================

app.MapPost("/api/payments", (
    HttpRequest httpRequest,
    PaymentRequest request) =>
{
    // Step 1: Validate Bearer Token
    if (!IsAuthorized(httpRequest, validToken))
    {
        return Results.Unauthorized();
    }

    // Step 2: Validate FromAccount
    if (string.IsNullOrWhiteSpace(request.FromAccount))
    {
        return Results.BadRequest(new
        {
            Message = "FromAccount is required"
        });
    }

    // Step 3: Validate ToAccount
    if (string.IsNullOrWhiteSpace(request.ToAccount))
    {
        return Results.BadRequest(new
        {
            Message = "ToAccount is required"
        });
    }

    // Step 4: Validate payment amount
    if (request.Amount <= 0)
    {
        return Results.BadRequest(new
        {
            Message = "Amount must be greater than zero"
        });
    }

    // Step 5: Create payment object
    var payment = new Payment
    {
        Id = nextId++,
        FromAccount = request.FromAccount,
        ToAccount = request.ToAccount,
        Amount = request.Amount,
        Status = "Success"
    };

    // Step 6: Store payment
    payments.Add(payment);

    // Return successful response
    return Results.Ok(payment);
});


// =====================================
// GET API - Retrieve Payment by ID
// =====================================

app.MapGet("/api/payments/{id}", (
    HttpRequest httpRequest,
    int id) =>
{
    // Step 1: Validate Bearer Token
    if (!IsAuthorized(httpRequest, validToken))
    {
        return Results.Unauthorized();
    }

    // Step 2: Search payment using ID
    var payment = payments.FirstOrDefault(p => p.Id == id);

    // Step 3: Return 404 if payment does not exist
    if (payment == null)
    {
        return Results.NotFound(new
        {
            Message = "Payment not found"
        });
    }

    // Return payment details
    return Results.Ok(payment);
});


// Start application
app.Run();


// =====================================
// Bearer Token Validation
// =====================================

static bool IsAuthorized(
    HttpRequest request,
    string validToken)
{
    var authorization =
        request.Headers.Authorization.ToString();

    return string.Equals(
        authorization,
        $"Bearer {validToken}",
        StringComparison.Ordinal);
}


// =====================================
// Payment Request Model
// =====================================

public record PaymentRequest(
    string FromAccount,
    string ToAccount,
    decimal Amount
);


// =====================================
// Payment Response Model
// =====================================

public class Payment
{
    public int Id { get; set; }

    public string FromAccount { get; set; } = "";

    public string ToAccount { get; set; } = "";

    public decimal Amount { get; set; }

    public string Status { get; set; } = "";
}

public record LoginRequest(
    string Username,
    string Password
);
