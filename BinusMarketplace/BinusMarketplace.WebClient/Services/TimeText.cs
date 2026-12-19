namespace BinusMarketplace.WebClient.Services;

public static class TimeText
{

    public static string Ago(DateTime? time)
    {
        if (time == null) return "unknown";

        var span = DateTime.UtcNow - time.Value.ToUniversalTime();
        if (span.TotalSeconds < 60) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min{((int)span.TotalMinutes == 1 ? "" : "s")} ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hour{((int)span.TotalHours == 1 ? "" : "s")} ago";
        return $"{(int)span.TotalDays} day{((int)span.TotalDays == 1 ? "" : "s")} ago";
    }
}
