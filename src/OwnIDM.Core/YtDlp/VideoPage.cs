namespace OwnIDM.Core.YtDlp;

/// <summary>
/// Recognises the addresses of video pages that publish no downloadable file (YouTube, Instagram), so a
/// pasted link goes to yt-dlp instead of being fetched as a plain web page.
/// </summary>
public static class VideoPage
{
    public static bool IsVideoPage(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && IsVideoPage(u);

    public static bool IsVideoPage(Uri u) => IsYouTube(u) || IsInstagram(u);

    private static bool IsYouTube(Uri u)
    {
        var host = u.Host.ToLowerInvariant();
        if (host == "youtu.be")
            return u.AbsolutePath.Length > 1;
        if (host is not ("youtube.com" or "www.youtube.com" or "m.youtube.com" or "music.youtube.com"))
            return false;
        return u.AbsolutePath == "/watch" && u.Query.Contains("v=", StringComparison.Ordinal) ||
               u.AbsolutePath.StartsWith("/shorts/", StringComparison.Ordinal) ||
               u.AbsolutePath.StartsWith("/live/", StringComparison.Ordinal);
    }

    /// <summary>
    /// A post, reel or IGTV video: /p/ID, /reel/ID, /reels/ID, /tv/ID, optionally after the account name
    /// (/user/reel/ID), as yt-dlp's Instagram extractor accepts them.
    /// </summary>
    private static bool IsInstagram(Uri u)
    {
        var host = u.Host.ToLowerInvariant();
        if (host is not ("instagram.com" or "www.instagram.com" or "m.instagram.com"))
            return false;
        var parts = u.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 3 && IsInstagramPostKind(parts[1]))
            parts = parts[1..];
        return parts.Length >= 2 && IsInstagramPostKind(parts[0]) && parts[1] != "audio";
    }

    private static bool IsInstagramPostKind(string segment) => segment is "p" or "reel" or "reels" or "tv";
}
