# AniTrack

AniTrack is a Windows desktop application for tracking the anime you watch, episode by episode. It shows which episode comes next in every series and keeps your library, progress and ratings on your computer. It does not play videos.

Semestral work for the IUR course at CTU in Prague.

**Status:** in development. The main window layout exists; the features below are planned.

## Planned features

- Search for anime online and add them to a personal library
- Mark the next episode as watched with one click or Ctrl+N
- Set progress by clicking an episode in the episode tracker
- See filler and recap episodes
- Track status (Watching, Plan to watch, On hold, Completed, Dropped), a 0–10 score and a note
- Filter and sort the library
- View statistics: episodes watched, estimated hours, shows per status, average score
- Switch between light and dark theme
- Use the library offline, and export or import it as JSON

## Technology

- C# and WPF, using the MVVM pattern
- .NET 10

The original design document specified .NET 8. Its support ended in November 2026, before this project's submission, so AniTrack uses .NET 10, the current long-term support release.

## Build and run

You need Windows 10 or 11, Git and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/Expleone/AniTrack.git
cd AniTrack
dotnet run --project AniTrack
```

You can also open `AniTrack.slnx` in a version of Visual Studio that supports .NET 10.

## Data source

Anime data will come from the [Tenrai API](https://tenrai.org/), a free, unofficial MyAnimeList API. It needs no API key. AniTrack is not affiliated with Tenrai or MyAnimeList.

The original design document specified the Jikan API. Its public service was [discontinued on 1 October 2026](https://github.com/jikan-me/jikan-rest/issues/613), so AniTrack uses Tenrai, which follows the same data format.

## Use of AI

Claude Code is used for specifications, code review and some documentation, including this README. Commits are marked `[human]` or `[ai]` according to who wrote the content. Details are in the [AI usage log](docs/ai-log.md).
