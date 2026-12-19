using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace BinusMarketplace.WebClient.Services;
public class FormClient
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public FormClient(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, url) { Content = content };

        var token = await _js.InvokeAsync<string?>("localStorage.getItem", "bm_token");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await _http.SendAsync(request);
    }
}
