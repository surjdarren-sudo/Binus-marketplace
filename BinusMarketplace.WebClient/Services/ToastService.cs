namespace BinusMarketplace.WebClient.Services;

public class ToastService
{
    public event Action? OnChange;
    public string? Message { get; private set; }
    public bool IsError { get; private set; }

    public void Show(string message, bool isError = false)
    {
        Message = message;
        IsError = isError;
        OnChange?.Invoke();
    }

    public void Hide()
    {
        Message = null;
        OnChange?.Invoke();
    }
}