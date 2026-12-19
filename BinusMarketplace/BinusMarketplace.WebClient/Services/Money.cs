using System.Globalization;

namespace BinusMarketplace.WebClient.Services;

public static class Money
{

    public static string Idr(decimal value)
        => "IDR " + value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".");
}
