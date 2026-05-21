using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DouyinRtmp
{
    public partial class DouyinForm : Form
    {
        private string _SessionId;
        private string _FullCookie;
        private string _Nickname;
        private string _DisplayId;

        public DouyinForm()
        {
            InitializeComponent();
            try {
                if (System.IO.File.Exists("ant.ico")) {
                    this.Icon = new Icon("ant.ico");
                }
            } catch { }
            this.Load += DouyinForm_Load;
        }

        private async void DouyinForm_Load(object sender, EventArgs e)
        {
            try
            {
                // 显式初始化 WebView2
                await douyinWebView.EnsureCoreWebView2Async(null);
                // 确保跳转到个人主页，这样方便提取信息
                douyinWebView.Source = new Uri("https://www.douyin.com/user/self");
            }
            catch (Exception ex)
            {
                MessageBox.Show("WebView2 初始化失败: " + ex.Message + "\n请确保已安装 WebView2 Runtime。");
            }
        }

        public string GetSessionId() { return this._SessionId; }
        public string GetFullCookie() { return this._FullCookie; }
        public string GetNickname() { return this._Nickname; }
        public string GetDisplayId() { return this._DisplayId; }

        private async void yes_button_Click(object sender, EventArgs e)
        {
            if (this.douyinWebView.CoreWebView2 == null)
            {
                MessageBox.Show("WebView2 尚未初始化完成。");
                return;
            }

            // 1. 通过 XPath 提取页面渲染后的完整用户信息
            try
            {
                string script = @"
                    (function() {
                        function getByXpath(path) {
                            try {
                                return document.evaluate(path, document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue;
                            } catch(e) { return null; }
                        }
                        
                        var nickEl = getByXpath('//*[@id=""user_detail_element""]/div/div[2]/div[2]/div[1]/h1/span/span/span/span/span/span');
                        var idEl = getByXpath('//*[@id=""user_detail_element""]/div/div[2]/div[2]/p/span[1]');
                        
                        return JSON.stringify({
                            nickname: nickEl ? nickEl.innerText : '',
                            displayId: idEl ? idEl.innerText.replace('抖音号：', '').trim() : ''
                        });
                    })()";
                
                string jsonResult = await this.douyinWebView.CoreWebView2.ExecuteScriptAsync(script);
                if (!string.IsNullOrEmpty(jsonResult) && jsonResult != "null")
                {
                    var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                    string cleanJson = System.Text.RegularExpressions.Regex.Unescape(jsonResult.Trim('"'));
                    var userInfo = serializer.Deserialize<Dictionary<string, string>>(cleanJson);
                    
                    if (userInfo != null)
                    {
                        if (userInfo.ContainsKey("nickname")) this._Nickname = userInfo["nickname"];
                        if (userInfo.ContainsKey("displayId")) this._DisplayId = userInfo["displayId"];
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("XPath提取用户信息失败: " + ex.Message);
            }
            
            // 2. 提取 Cookie
            var cookies = await this.douyinWebView.CoreWebView2.CookieManager.GetCookiesAsync("https://www.douyin.com");
            System.Collections.Generic.List<string> cookieList = new System.Collections.Generic.List<string>();
            bool hasSessionId = false;

            foreach (CoreWebView2Cookie cookie in cookies)
            {
                cookieList.Add(cookie.Name + "=" + cookie.Value);
                if (string.Equals(cookie.Name, "sessionid", StringComparison.OrdinalIgnoreCase))
                {
                    this._SessionId = cookie.Value;
                    hasSessionId = true;
                }
            }

            if (hasSessionId)
            {
                this._FullCookie = string.Join("; ", cookieList.ToArray());
                this.DialogResult = DialogResult.OK;
                return;
            }
            
            MessageBox.Show("未找到 sessionid，请确保已成功登录。");
        }

        private void Close_button_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
