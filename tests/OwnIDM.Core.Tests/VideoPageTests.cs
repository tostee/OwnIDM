using OwnIDM.Core.YtDlp;

namespace OwnIDM.Core.Tests;

public class VideoPageTests
{
    [Theory]
    [InlineData("https://www.instagram.com/reels/DgtMrsaOsmn/")]
    [InlineData("https://www.instagram.com/reel/DgtMrsaOsmn/?igsh=MWQ1ZGUxMzBkMA==")]
    [InlineData("https://instagram.com/p/DgtMrsaOsmn")]
    [InlineData("https://www.instagram.com/tv/DgtMrsaOsmn/")]
    [InlineData("https://www.instagram.com/crunchyargentina/reel/DgtMrsaOsmn/")]
    [InlineData("https://www.youtube.com/watch?v=aqz-KE-bpKQ")]
    [InlineData("https://youtu.be/aqz-KE-bpKQ")]
    [InlineData("https://www.youtube.com/shorts/aqz-KE-bpKQ")]
    public void Video_pages_go_to_yt_dlp(string url) => Assert.True(VideoPage.IsVideoPage(url));

    [Theory]
    [InlineData("https://www.instagram.com/")]
    [InlineData("https://www.instagram.com/crunchyargentina/")]
    [InlineData("https://www.instagram.com/reels/")]
    [InlineData("https://www.instagram.com/reels/audio/123456/")]
    [InlineData("https://www.instagram.com/explore/tags/argentina/")]
    [InlineData("https://notinstagram.com/reel/DgtMrsaOsmn/")]
    [InlineData("https://www.youtube.com/")]
    [InlineData("https://example.com/video.mp4")]
    [InlineData("no es una dirección")]
    public void Other_addresses_are_plain_downloads(string url) => Assert.False(VideoPage.IsVideoPage(url));
}
