# Find Subtitles

A right-click menu for Windows that finds subtitles for a video file.

Right-click a video, pick a language, and the `.srt` file lands beside the video. VLC and most players load it by themselves.

## What you get

- A **Subtitles** entry in the Explorer right-click menu of video files.
- **All** searches every language you ticked.
- One entry per language searches only that language.
- **Settings** opens a window for the languages, the optional account and the update check.
- A progress window with one section per video and one row per language.
- It works on several selected videos at once.
- The program speaks 40 languages, three of them right to left. Setup asks which one, and **Settings** changes it.
- A language is missing or reads wrong? **Settings** has a link to report it.

## Install

1. Download `FindSubtitles.exe` from the [latest release](../../releases/latest).
2. Run it and answer Yes. No admin rights are needed.
3. Right-click a video file. On Windows 11 choose **Show more options** first.

Windows shows an "unknown publisher" warning on first run, because the file is not code-signed.

## Requirements

- Windows 10 or 11.
- Nothing else to install.

## Subtitles and limits

Subtitles provided by [OpenSubtitles.com](https://www.opensubtitles.com).

- The limit is set by OpenSubtitles.com, not by this program: 5 downloads per 24 hours per internet address.
- Searching is not counted, only downloads.
- The progress window shows how many downloads OpenSubtitles.com still allows and when new ones come.
- That limit is for use without an account.
- With your own free OpenSubtitles.com account it allows 20 per day, with a VIP account 1000.
- The account is optional. It is entered in **Settings**, with the user name, not the email address.
- Windows keeps the password in its Credential Manager. The program folder holds no password.
- The password is sent only to OpenSubtitles.com.
- A search sends the video's file name and a short file hash. The video itself is never sent.

## Updates

- The installed program asks GitHub for the latest release each time a search or **Settings** opens.
- That request goes to `api.github.com` and carries nothing about you or your files.
- When a newer version exists, a dialog asks: **Update**, **Not now** or **Skip this version**.
- Update installs the new version when you close the window. Your search is not interrupted.
- A message confirms the new version when the update is done.
- Not now keeps the dialog away for 24 hours.
- Skip this version stops the question until a newer version appears.
- After a skip the right-click menu offers **Update Find Subtitles**, until the update is done.
- **Settings** has a **Check for updates** button that asks again, also after Not now or a skip.
- Nothing is installed without your choice.
- The download comes from the releases of this repository and is checked against its SHA-256 file.

## Where things live

| what | where |
|---|---|
| program and its licence | `%LOCALAPPDATA%\Programs\FindSubtitles` |
| settings | `%APPDATA%\FindSubtitles` |
| account, if you add one | Windows Credential Manager |
| menu | registry, current user only |
| Start menu entry | **Find Subtitles**, opens **Settings** |

Uninstall it from **Settings, Apps, Installed apps**.

- The program, the menu and the Start menu entry are always removed.
- The uninstall asks whether to keep your settings and your account for a later install.
- A silent uninstall keeps them.

## How it works

- One file, `FindSubtitles.exe`, a small .NET Framework 4.8 program. Windows already has that framework.
- It talks to the [OpenSubtitles.com REST API](https://opensubtitles.stoplight.io/docs/opensubtitles-api) directly.
- It ships no third-party code.
- Up to three searches run at the same time.
- The best subtitle is picked in this order: same file hash, same film or series title, closest release name, trusted uploader, download count.
- A subtitle that is already beside the video is left alone and shown as "already here".

## Supported video types

`mp4`, `mkv`, `avi`, `mov`, `wmv`, `m4v`, `webm`, `mpg`, `mpeg`, `ts`, `m2ts`, `flv`, `3gp`, `ogv`

## Build it yourself

Releases are built by GitHub Actions from a version tag. See `.github/workflows/release.yml`.

By hand, with the compiler that ships with Windows:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /out:build\FindSubtitles.exe /resource:LICENSE,FindSubtitles.LICENSE /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.Web.Extensions.dll app\*.cs
```

The OpenSubtitles application key is not in this repository. The release build takes it from a repository secret and writes it into `app/ApiKey.cs`. A build without a key starts, but cannot search.

## Commands of FindSubtitles.exe

| command | effect |
|---|---|
| `find <video> [--languages en,it]` | search, shows the progress window |
| `languages` | opens the settings window |
| `install [--quiet]` | copies itself into the program folder and adds the menu |
| `uninstall [--quiet]` | removes the program and the menu, and asks whether to keep the settings and the stored account |
| `register` | writes the right-click menu for the current user |
| `unregister` | removes the right-click menu |

## Licence

Find Subtitles is released under the [MIT licence](LICENSE). The licence text is also written beside the installed program.

The program contains no third-party code. Subtitles are not part of it and are not covered by this licence. They belong to their rights holders.
