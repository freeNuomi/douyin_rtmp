using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace DouyinRtmp
{
    public class LiveRoomInfo
    {
        public string room_id { get; set; }
        public string stream_id { get; set; }
        public string rtmp_push_url { get; set; }
        public string rtmp_pull_url { get; set; }
        public string title { get; set; }
        public int status { get; set; }
        public string user_id { get; set; }

        public LiveRoomInfo(Dictionary<string, object> data)
        {
            if (data.ContainsKey("id")) this.room_id = data["id"].ToString();
            else if (data.ContainsKey("room_id")) this.room_id = data["room_id"].ToString();
            else this.room_id = "";

            this.stream_id = data.ContainsKey("stream_id") ? data["stream_id"].ToString() : "";
            
            if (data.ContainsKey("stream_url"))
            {
                object streamUrlObj = data["stream_url"];
                Dictionary<string, object> stream_url = null;
                
                if (streamUrlObj is Dictionary<string, object>)
                {
                    stream_url = (Dictionary<string, object>)streamUrlObj;
                }
                else if (streamUrlObj is string)
                {
                    try {
                        var serializer = new JavaScriptSerializer();
                        stream_url = serializer.Deserialize<Dictionary<string, object>>((string)streamUrlObj);
                    } catch { }
                }

                if (stream_url != null)
                {
                    if (stream_url.ContainsKey("rtmp_push_url"))
                        this.rtmp_push_url = stream_url["rtmp_push_url"].ToString();
                    else if (stream_url.ContainsKey("push_url"))
                        this.rtmp_push_url = stream_url["push_url"].ToString();

                    if (stream_url.ContainsKey("rtmp_pull_url"))
                        this.rtmp_pull_url = stream_url["rtmp_pull_url"].ToString();
                }
            }

            // 备选方案：如果 stream_url 没找到，尝试在根节点找
            if (string.IsNullOrEmpty(this.rtmp_push_url))
            {
                if (data.ContainsKey("rtmp_push_url")) this.rtmp_push_url = data["rtmp_push_url"].ToString();
                else if (data.ContainsKey("push_url")) this.rtmp_push_url = data["push_url"].ToString();
            }
            
            this.title = data.ContainsKey("title") ? data["title"].ToString() : "";
            if (data.ContainsKey("status"))
            {
                try {
                    this.status = Convert.ToInt32(data["status"]);
                } catch { this.status = 0; }
            }
            this.user_id = data.ContainsKey("owner_user_id") ? data["owner_user_id"].ToString() : "";
        }

        public string GetRtmpPushAddres()
        {
            if (string.IsNullOrEmpty(rtmp_push_url)) return "";
            int num = this.rtmp_push_url.LastIndexOf('/');
            if (num < 0) return rtmp_push_url;
            return this.rtmp_push_url.Substring(0, num);
        }

        public string GetRtmpPushPasswd()
        {
            if (string.IsNullOrEmpty(rtmp_push_url)) return "";
            int num = this.rtmp_push_url.LastIndexOf('/');
            if (num < 0) return "";
            return this.rtmp_push_url.Substring(num + 1);
        }

        public string GetStatusText()
        {
            switch (this.status)
            {
                case 1: return "未开始";
                case 2: return "直播中";
                case 3: return "暂停中";
                case 4: return "已结束";
                default: return "未知";
            }
        }
    }
}
