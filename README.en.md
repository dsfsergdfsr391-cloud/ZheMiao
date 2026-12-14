# ZheMiao · English listening practice for Windows

[![Download for Windows](https://img.shields.io/badge/Windows-Download%20for%20Windows-126956?style=for-the-badge)](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao.exe)

**[Download for Windows (.exe)](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao.exe)** · [ZIP](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/download/v5.9.2/ZheMiao-Windows.zip) · [v5.9.2](https://github.com/dsfsergdfsr391-cloud/ZheMiao/releases/tag/v5.9.2)

[简体中文](README.md) · **English**

ZheMiao is a Windows desktop overlay that covers subtitles while you practice listening to English. It works even when captions are burned into a video. Listen first, then reveal the words to check what you heard. No video editing or browser extension is required.

![English controls for the subtitle mask, corner radius and transparency](ui-en.png)

## Try a short listening exercise

Pick 20–30 seconds of speech. Cover the captions and summarize the main idea after one listen. Replay the clip and write down any words or sounds you missed. Press Ctrl + Alt + H to uncover the text and check your notes. Press it again and shadow the speaker without reading.

| What you watch | How to practice |
|---|---|
| TED Talks and lectures | Cover the captions while keeping slides visible. Pause after each section and restate the argument. |
| Video podcasts and interviews | For a fixed camera, pause on a caption-free frame and sample the exact area. Switch to Black when the camera changes to avoid a stale background. |
| Movies and TV with bilingual subtitles | Cover only the translation at first. Once you know the scene, extend the mask over both lines. |
| News and online courses | Write down names, numbers or key phrases before revealing the captions. Narrow the mask to keep charts visible. |

## Getting started

1. Run ZheMiao.exe on Windows. If you have the source files only, follow the build instructions below. Size your browser or desktop player before positioning the mask.
2. Drag the middle of the mask to move it. Drag any edge or corner to resize it. Hover over it to reveal the toolbar.
3. Choose **Black** or **Gradient**. For complete coverage, open **···** and set both Radius and Transparency to zero.
4. Select **Lock** to pass clicks through to the video controls. Select **Unlock** on the toolbar or from the cat icon’s system tray menu to move the mask again.
5. Choose **简体中文** in **···** or the tray menu to switch languages. The first launch uses Chinese on a Chinese Windows interface and English otherwise.

## Controls and shortcuts

| Control | What it does |
|---|---|
| Sample | Pause playback first. Drag the yellow frame to select a source. The green frame previews the result. Drag edges to resize independently or use the wheel to scale. The sample stretches to fill the mask. |
| R / Enter / Esc | During sampling, R aligns the source with the mask. Choose a caption-free frame first. Press Enter or double-click inside the yellow frame to apply. Esc or right-click cancels. |
| ··· | Set the corner radius from 0 to 80 px and transparency from 0 to 95%. Higher transparency reveals more of the video. Reset restores these two values. |
| Hide | Reveal subtitles temporarily. Press Ctrl + Alt + H or double-click the cat icon in the Windows notification area to restore the mask. Use the tray menu if the shortcut is unavailable. |
| Exit | Close ZheMiao. Position, size, mode, appearance and language are saved. The mask starts unlocked. |

## Platform, privacy and limitations

- Windows desktop only. Developed and tested on Windows 10. Windows 11, mixed-DPI displays and exclusive fullscreen playback have not been fully tested.
- The mask stays at fixed screen coordinates. Realign it after scrolling or moving a player. A static sample cannot reconstruct moving backgrounds. Protected video may block capture.
- Sampling temporarily captures the entire virtual desktop, including other displays, in memory. No images are uploaded. In Sample mode, only the selected patch is saved with the settings, encrypted for the current Windows account. Saving Black or Gradient mode removes the patch from the settings file.
- Preferences live in %LOCALAPPDATA%\GlassMask. The language is stored in language.txt and other settings in desktop.dat. If the mask moves off-screen, quit the app, rename desktop.dat as a backup and relaunch.

## Build from source

In the source folder, run PowerShell on Windows with .NET Framework 4.x and the 64-bit C# compiler installed.

~~~powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Security.dll /target:winexe /win32icon:Zhemiao.ico /out:ZheMiao.exe Zhemiao.cs
~~~

