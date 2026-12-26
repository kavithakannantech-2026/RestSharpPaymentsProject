
using System.Text.Json;

public static class TestDataReader
{
    private static readonly JsonSerializerOptions options =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    public static List<PaymentTestData> GetPaymentData(
        string dataType)
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "TestData",
            "PaymentTestData.json");

        string json = File.ReadAllText(filePath);

        using JsonDocument document =
            JsonDocument.Parse(json);

        string data = document.RootElement
            .GetProperty(dataType)
            .GetRawText();

        return JsonSerializer.Deserialize<List<PaymentTestData>>(
            data, options) ?? new List<PaymentTestData>();
    }
}
