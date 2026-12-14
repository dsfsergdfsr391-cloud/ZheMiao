# 遮喵 ZheMiao · Windows 英语学习辅助工具

**简体中文** · [English](README.en.md)

[![下载 Windows 版](https://img.shields.io/badge/Windows-下载%20Windows%20版-126956?style=for-the-badge)](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao.exe)

**[下载 Windows 版 (.exe)](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao.exe)** · [ZIP](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao-Windows.zip) · [v5.9.2](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/tag/v5.9.2)

遮喵是一款 Windows 桌面字幕遮挡工具。看英语视频时，如果字幕已经嵌进画面、播放器里关不掉，可以把遮挡条放在字幕上，先听一遍，再揭开核对。它不修改原视频，也不需要安装浏览器插件。

![遮喵中文界面，含圆角、透明度和语言切换](ui-zh.png)

## 用一段视频练听力

挑一段 20–30 秒的对话。第一次遮住字幕，听完用一句话概括内容。第二次重听，记下没听清的词或连读。按 Ctrl + Alt + H 暂时隐藏遮挡条，对照字幕查漏。再按一次恢复遮挡，跟读同一段。

| 学习材料 | 试试这样用 |
|---|---|
| TED 演讲、公开课 | 只盖住底部字幕，保留幻灯片和图表。每段结束后复述讲者的论点。 |
| 视频播客、访谈 | 固定机位可以暂停在字幕消失的一帧，取样原位置。换镜头时切回纯黑，避免旧背景留在画面上。 |
| 双语电影、美剧 | 缩小遮挡条高度，只遮中文、保留英文提示。熟悉情节后再遮住两行。 |
| 新闻、英语网课 | 听写数字、人名或关键词，再隐藏遮挡条核对。需要同时看底部图表时缩小遮挡范围。 |

## 快速上手

1. 在 Windows 上运行 ZheMiao.exe。若只有源码，请按下方步骤编译。打开浏览器视频或本地播放器，先确定窗口大小。
2. 按住遮挡条中间拖动，拉边缘或四角调整尺寸。鼠标悬停会显示工具栏。
3. 选择「纯黑」或「渐变」。想完全盖住字幕，请到「···」把透明度和圆角都设为 0。
4. 点击「锁定」开启鼠标穿透，方便操作下方进度条。要恢复拖动，点「解锁」或右键任务栏通知区域的小猫图标选择解锁。
5. 在「···」里点 English，或右键托盘图标切换语言。首次启动跟随 Windows 界面语言，非中文环境默认使用英文。

## 功能与快捷键

| 控件 | 用法 |
|---|---|
| 取样 | 暂停视频后点击取样。移动黄色取样框，绿色框预览结果。拖动边角自由缩放，滚轮等比例缩放。取样会拉伸铺满遮挡区。 |
| R / Enter / Esc | 取样时按 R 对齐原位，Enter 或双击黄框内确认，Esc 或右键取消。原位取样请先找无字幕帧。 |
| ··· | 圆角 0–80 px，透明度 0–95%。数值越高越透。重置只恢复这两项。 |
| 隐藏 | 暂时看见字幕。按 Ctrl + Alt + H 或双击托盘小猫恢复。快捷键被占用时可用托盘右键菜单。 |
| 退出 | 关闭程序。位置、尺寸、模式、外观和语言会保存。再次启动时默认解锁。 |

## 平台、隐私与限制

- Windows 桌面版。开发与测试环境为 Windows 10，尚未全面验证 Windows 11、多屏不同缩放比例和独占全屏。
- 遮挡条固定在屏幕坐标上，不跟随网页滚动或镜头移动。移动播放器后需重新对齐。静态取样不会自动修复运动背景。受保护的视频可能无法取样。
- 取样时会把整个虚拟桌面（包括其他显示器）暂时读入内存。程序不会上传画面。取样模式下，选中的图块用当前 Windows 账户加密后随配置保存。切到纯黑或渐变并完成保存后，配置将不再包含图块。
- 设置目录为 %LOCALAPPDATA%\GlassMask。语言存在 language.txt 中，其余偏好存在 desktop.dat 中。若遮挡条移出屏幕，可退出后将 desktop.dat 改名备份，再启动恢复默认位置。

## 从源码编译

在装有 .NET Framework 4.x 和 64 位 C# 编译器的 Windows 上，从源码目录运行 PowerShell。

~~~powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Security.dll /target:winexe /win32icon:Zhemiao.ico /out:ZheMiao.exe Zhemiao.cs
~~~

