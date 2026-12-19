using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BinusMarketplace.WebClient.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly TokenStore _tokens;

    public ApiClient(HttpClient http, TokenStore tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    private async Task AttachTokenAsync()
    {
        var token = await _tokens.GetAsync();

        _http.DefaultRequestHeaders.Authorization =
            string.IsNullOrWhiteSpace(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        await AttachTokenAsync();
        return await _http.GetAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string url, T body)
    {
        await AttachTokenAsync();
        return await _http.PostAsJsonAsync(url, body);
    }

    public async Task<T?> GetJsonAsync<T>(string url)
    {
        var response = await GetAsync(url);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<T>()
            : default;
    }
}