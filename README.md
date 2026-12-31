# AniTrack

AniTrack is a Windows desktop application for tracking the anime you watch, episode by episode. It shows which episode comes next in every series and keeps your library, progress and ratings on your computer. It does not play videos.

Semestral work for the IUR course at CTU in Prague.

![AniTrack library with a selected show, its details and its episodes](docs/screenshot.png)

## Features

- Search for anime online and add shows to your library
- Mark the next episode as watched with one click, or with Ctrl+N for the selected show
- Click an episode to set your progress, or right-click a watched one to skip it
- See filler and recap episodes in different colors
- Track status (Watching, Completed, On hold, Dropped, Plan to watch), a score from 0 to 10 and a note
- Filter the library by title and status, and sort it
- Switch between light and dark theme
- Use the library offline, and export or import it as JSON

The planned Statistics page was not implemented because of time. The [semestral document](docs/AniTrack-Semestral-Document.pdf) lists the state of every requirement.

## Technology

- C# and WPF, using the MVVM pattern
- .NET 10

The original design document mentioned .NET 8 by mistake. The plan was to use the latest version.

## Build and run

You need Windows 10 or 11, Git and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://gitlab.fel.cvut.cz/holubiho/AniTrack.git
cd AniTrack
dotnet run --project AniTrack
```

You can also open `AniTrack.slnx` in a version of Visual Studio that supports .NET 10.

### Try it with sample data

Click **Import Library** and choose `samples/library.json`. The import replaces the shows in your current library, so export it first if you want to keep it.

The library is saved in `%LOCALAPPDATA%\AniTrack\library.json`.

## Data source

Anime data comes from the [Tenrai API](https://tenrai.org/), a free, unofficial MyAnimeList API. It needs no API key. AniTrack is not affiliated with Tenrai or MyAnimeList.

The original design document specified the Jikan API. Its public service was [discontinued on 1 October 2026](https://github.com/jikan-me/jikan-rest/issues/613), so AniTrack uses Tenrai, which follows the same data format.

## Documentation

- [Semestral document](docs/AniTrack-Semestral-Document.pdf)
- [Original design document](docs/AniTrack-Design-Document.pdf)
- [Cognitive walkthrough](docs/walkthrough.md)
- [AI usage log](docs/ai-log.md)

## Use of AI

Claude Code was used for specifications, code review, the navigation style, the sample data and the documentation, including this README. Commits are marked `[human]` or `[ai]` according to who wrote the content. Details are in the [AI usage log](docs/ai-log.md).
