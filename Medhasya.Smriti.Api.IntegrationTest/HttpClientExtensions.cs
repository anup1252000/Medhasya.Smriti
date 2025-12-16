using System.Net.Http.Json;
using System.Text.Json;

namespace Medhasya.Smriti.Api.IntegrationTest;

public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static Task<HttpResponseMessage> PostAsJsonAsync<TValue>(
        this HttpClient client,
        string requestUri,
        TValue value,
        JsonSerializerOptions? options = null)
    {
        return client.PostAsJsonAsync(requestUri, value, options ?? JsonOptions);
    }

    public static Task<HttpResponseMessage> PutAsJsonAsync<TValue>(
        this HttpClient client,
        string requestUri,
        TValue value,
        JsonSerializerOptions? options = null)
    {
        return client.PutAsJsonAsync(requestUri, value, options ?? JsonOptions);
    }

    public static async Task<T?> ReadFromJsonAsync<T>(
        this HttpContent content,
        JsonSerializerOptions? options = null)
    {
        return await content.ReadFromJsonAsync<T>(options ?? JsonOptions);
    }
}