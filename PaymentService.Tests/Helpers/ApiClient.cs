
using RestSharp;

public class ApiClient
{
    private readonly RestClient _client;
    private readonly string _accessToken;

    public ApiClient(RestClient client, string accessToken)
    {
        _client = client;
        _accessToken = accessToken;
    }

    // Reusable request creation
    private RestRequest CreateRequest(
        string endpoint,
        Method method,
        bool useToken = true)
    {
        var request = new RestRequest(endpoint, method);

        if (useToken && !string.IsNullOrEmpty(_accessToken))
        {
            request.AddHeader(
                "Authorization",
                $"Bearer {_accessToken}");
        }

        return request;
    }

    // GET API
    public async Task<RestResponse> GetAsync(
        string endpoint,
        bool useToken = true)
    {
        var request = CreateRequest(
            endpoint, Method.Get, useToken);

        return await _client.ExecuteAsync(request);
    }

    // POST API
    public async Task<RestResponse> PostAsync<T>(
        string endpoint,
        T body,
        bool useToken = true)
        where T : class
    {
        var request = CreateRequest(
            endpoint, Method.Post, useToken);

        request.AddJsonBody(body);

        return await _client.ExecuteAsync(request);
    }
}
