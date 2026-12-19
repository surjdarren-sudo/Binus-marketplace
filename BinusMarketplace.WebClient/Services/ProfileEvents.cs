namespace BinusMarketplace.WebClient.Services;


public static class ProfileEvents
{
    public static event Action? Changed;

    public static void Raise() => Changed?.Invoke();
}
