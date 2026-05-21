using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DouyinRtmp
{
    public partial class Form1 : Form
    {
        private string session_id;

        public Form1()
        {
            InitializeComponent();
            try {
                if (System.IO.File.Exists("ant.ico")) {
                    this.Icon = new Icon("ant.ico");
                }
            } catch { }
        }

        private void btnLoginDouyin_Click(object sender, EventArgs e)
        {
            DouyinForm douyinForm = new DouyinForm();
            if (douyinForm.ShowDialog() == DialogResult.OK)
            {
                this.session_id = douyinForm.GetSessionId();
                string fullCookie = douyinForm.GetFullCookie();
                
                try
                {
                    // 优先使用从浏览器直接抓取到的用户信息
                    string nickname = douyinForm.GetNickname();
                    string displayId = douyinForm.GetDisplayId();

                    if (!string.IsNullOrEmpty(nickname))
                    {
                        lblUserName.Text = nickname;
                        lblUserId.Text = "抖音号：" + (string.IsNullOrEmpty(displayId) ? "未设置" : displayId);
                    }
                    // 获取当前可执行程序所在目录
                    string iniPath = System.IO.Path.Combine(Application.StartupPath, "Cookie.ini");
                    System.IO.File.WriteAllText(iniPath, fullCookie, Encoding.UTF8);
                    MessageBox.Show("登录成功！");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("登录成功但显示用户信息失败: " + ex.Message);
                }
            }
        }


        private async void btnGetStreamCode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.session_id))
            {
                MessageBox.Show("请先登录抖音！");
                return;
            }

            try
            {
                var response = await CapturedRequestData.CreateAsync(this.session_id);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                    var json = serializer.Deserialize<Dictionary<string, object>>(content);

                    if (json.ContainsKey("data") && json["data"] != null)
                    {
                        Dictionary<string, object> data = null;
                        if (json["data"] is Dictionary<string, object>)
                        {
                            data = (Dictionary<string, object>)json["data"];
                        }
                        else if (json["data"] is System.Collections.ArrayList)
                        {
                            var list = (System.Collections.ArrayList)json["data"];
                            if (list.Count > 0) data = list[0] as Dictionary<string, object>;
                        }

                        if (data != null && (data.ContainsKey("id") || data.ContainsKey("room_id")))
                        {
                            LiveRoomInfo roomInfo = new LiveRoomInfo(data);
                            string pushUrl = roomInfo.GetRtmpPushAddres();
                            string pushKey = roomInfo.GetRtmpPushPasswd();

                            this.txtStreamUrl.Text = pushUrl;
                            this.txtStreamKey.Text = pushKey;

                            if (string.IsNullOrEmpty(pushUrl))
                            {
                                MessageBox.Show("获取成功，但未找到推流地址。直播间状态：" + roomInfo.GetStatusText());
                            }
                            else
                            {
                                MessageBox.Show("获取推流码成功！直播间状态：" + roomInfo.GetStatusText());
                            }
                        }
                        else
                        {
                            MessageBox.Show("未获取到有效的直播间信息，请确认是否已开启直播。");
                        }
                    }
                    else
                    {
                        MessageBox.Show("获取失败：响应数据格式错误。");
                    }
                }
                else
                {
                    MessageBox.Show("获取失败，状态码：" + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("获取推流码出错：" + ex.Message);
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
