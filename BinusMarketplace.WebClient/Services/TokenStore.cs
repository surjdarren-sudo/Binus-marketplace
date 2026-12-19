using Microsoft.JSInterop;

namespace BinusMarketplace.WebClient.Services;

public class TokenStore
{
    private const string Key = "bm_token";
    private readonly IJSRuntime _js;

    public TokenStore(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<string?> GetAsync()
        => await _js.InvokeAsync<string?>("localStorage.getItem", Key);

    public async Task SetAsync(string token)
        => await _js.InvokeVoidAsync("localStorage.setItem", Key, token);

    public async Task ClearAsync()
        => await _js.InvokeVoidAsync("localStorage.removeItem", Key);
}