
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using NLog;
using Allure.NUnit;

[AllureNUnit]
public class BaseTest
{
    protected RestClient client = null!;
    protected ApiClient apiClient = null!;
    protected string accessToken = "";

    protected IConfiguration configuration = null!;

    private static readonly Logger logger =
        LogManager.GetCurrentClassLogger();

    private readonly JsonSerializerOptions jsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    [OneTimeSetUp]
    public void ConfigureLogging()
    {
        LogManager.Setup().LoadConfigurationFromFile(
            Path.Combine(
                AppContext.BaseDirectory,
                "NLog.config"));

        logger.Info("API automation test execution started");
    }


    [SetUp]
    public async Task Setup()
    {
        logger.Info("Setting up API test");

        try
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string baseUrl =
                configuration["ApiSettings:BaseUrl"]!;

            string username =
                configuration["TestCredentials:Username"]!;

            string password =
                configuration["TestCredentials:Password"]!;

            client = new RestClient(baseUrl);

            var request =
                new RestRequest("/api/login", Method.Post);

            request.AddJsonBody(new
            {
                Username = username,
                Password = password
            });

            logger.Info("Calling Login API");

            var response = await client.ExecuteAsync(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Login API failed");

            var loginData =
                JsonSerializer.Deserialize<LoginResponse>(
                    response.Content!,
                    jsonOptions);

            Assert.That(loginData, Is.Not.Null);
            Assert.That(loginData!.AccessToken, Is.Not.Empty);

            accessToken = loginData.AccessToken;

            apiClient = new ApiClient(client, accessToken);

            logger.Info("Authentication successful");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Test setup failed");
            throw;
        }
    }

    [TearDown]
    public void Cleanup()
    {
        logger.Info("Cleaning up API test");

        client?.Dispose();
    }

    [OneTimeTearDown]
    public void FinishLogging()
    {
        logger.Info("API automation test execution completed");
        LogManager.Shutdown();
    }
}