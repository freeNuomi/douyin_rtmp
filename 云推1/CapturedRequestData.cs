using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DouyinRtmp
{
    public class CapturedRequestData
    {
        public static async Task<HttpResponseMessage> CreateAsync(string sessionid)
        {
            string text = "https://webcast.amemv.com/webcast/room/get_latest_room/";
            Dictionary<string, string> dictionary = new Dictionary<string, string>
            {
                { "ac", "wifi" },
                { "app_name", "webcast_mate" },
                { "version_code", "2.2.9" },
                { "device_platform", "windows" },
                { "webcast_sdk_version", "1520" },
                { "resolution", "1920*1080" },
                { "os_version", "10.0.19043" },
                { "language", "zh" },
                { "aid", "2079" },
                { "live_id", "1" },
                { "channel", "online" }
            };
            string text2 = string.Join("&", dictionary.Select(kvp => Uri.EscapeDataString(kvp.Key) + "=" + Uri.EscapeDataString(kvp.Value)));
            string text3 = text + "?" + text2;
            
            CookieContainer cookieContainer = new CookieContainer();
            cookieContainer.Add(new Uri("https://webcast.amemv.com"), new Cookie("sessionid", sessionid));
            
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            HttpClient client = new HttpClient(httpClientHandler);
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://www.douyin.com/");
            
            // 使用 POST 请求获取最新直播间信息
            return await client.PostAsync(text3, new StringContent("", Encoding.UTF8, "application/x-www-form-urlencoded"));
        }
    }
}
