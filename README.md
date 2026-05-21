# DouyinRtmp (小蚂蚁助播系统) 🚀

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg)](https://dotnet.microsoft.com/download)
[![Framework](https://img.shields.io/badge/framework-.NET%204.8-orange.svg)](https://dotnet.microsoft.com/download/dotnet-framework/net48)

**DouyinRtmp (小蚂蚁助播系统)** 是一款专为抖音主播设计的轻量级开源工具，旨在解决抖音直播时难以直接获取 RTMP 推流地址和密钥的问题。通过本工具，您可以一键抓取当前直播间的推流信息，轻松对接 OBS、Vmix 等专业推流软件。

---

## ✨ 核心功能

- **🔑 一键获取**: 登录后自动识别直播间，快速提取推流地址（RTMP URL）和推流密钥（Stream Key）。
- **🌐 深度兼容**: 采用内置 WebView2 引擎，完美支持抖音官方登录流程，安全稳定。
- **📊 状态监控**: 实时显示直播间当前状态（未开始、直播中、已结束等）。
- **🎨 现代界面**: 极致精简的卡片式 UI 设计，深色模式适配，视觉体验通透舒适。
- **⚙️ 零配置**: 无需复杂的网络抓包环境，开箱即用。

---

## 🛠️ 技术架构

- **语言**: C#
- **框架**: .NET Framework 4.8 / WinForms
- **核心组件**: 
  - `Microsoft.Edge.WebView2`: 用于模拟浏览器环境及安全登录。
  - `HttpClient`: 高性能网络请求处理。
  - `JavaScriptSerializer`: 轻量级 JSON 数据解析。

---

## 🚀 快速开始

### 准备工作
1. 确保您的电脑已安装 [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) 或更高版本。
2. 确保已安装 [WebView2 Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/)（现代 Windows 系统通常自带）。

### 使用步骤
1. **下载并运行**: 下载最新 Release 版本并运行 `DouyinRtmp.exe`。
2. **登录抖音**: 点击“登录抖音”按钮，在弹出的窗口中完成扫码或账号登录。
3. **获取推流码**: 登录成功后回到主界面，点击“获取推流码”按钮。
4. **开始推流**: 将获取到的推流地址和密钥复制到 OBS 的推流设置中即可开始直播。

---

## 📸 界面预览

![软件图](./软件图.jpg)
> **提示**: 界面采用沉浸式深色设计，左侧显示用户信息，中间直观展示推流数据。

---

## ⚖️ 免责声明

本工具仅供学习和研究使用，请勿用于任何违反抖音平台协议或法律法规的行为。开发者不承担因使用本工具而产生的任何法律责任。

---

## 🤝 交流与支持

如果您觉得这个项目对您有帮助，欢迎给一个 **Star** ⭐！

- **技术交流群**: [118761091](https://qm.qq.com/cgi-bin/qm/qr?k=YOUR_QUICK_LINK) (点击加入或搜索群号)
- **GitHub 主页**: [freeNuomi](https://github.com/freeNuomi)
- **提交问题**: [Issues](https://github.com/freeNuomi/douyin_rtmp/issues)

---

**Made with ❤️ by [freeNuomi](https://github.com/freeNuomi)**
