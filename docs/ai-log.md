# AI usage log

This log records how AI was used in AniTrack. The entries are written by the AI tool and checked by the author.

**Tool:** Claude Code (model Claude Opus 5.6), unless an entry says otherwise.

**Commit marks:** `[human]` means the author wrote the content; `[ai]` means the AI wrote it.

| Date | What I asked | What I got | What I used or changed | Related commit |
|---|---|---|---|---|
| 2026-12-22 | A spec for the first step: repository, README, `.gitignore` and an empty 3-column window | Requirements for the window, README, log and commits, with a completion checklist; no code | Used as the basis for the window, which I wrote myself | `[human] Add three-column main window layout` |
| 2026-12-22 | Included in the spec: which .NET version to target | A recommendation to use .NET 10, because .NET 8 support ended in November 2026 | Accepted; the project already targeted .NET 10 | `[ai] Write README` |
| 2026-12-22 | Whether WinUI 3 is worth using instead of WPF | A recommendation to stay with WPF because of the approved design, the time left and the submission risk | Stayed with WPF | None |
| 2026-12-22 | A review of my main window layout | Four main findings: duplicate theme option, no minimum size, no column separation, generic text; also smaller suggestions | Fixed the first two. Postponed column separation to the styling step and kept the generic text until the views exist. Rejected adding the app name to the navigation, because the title bar already shows it | `[human] Add three-column main window layout` |
| 2026-12-22 | To write the README | The complete README text | Used the AI's text | `[ai] Write README` |
| 2026-12-22 | To write this log | The log structure and the entries above | Used the AI's text | `[ai] Start AI usage log` |
