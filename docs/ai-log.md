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
| 2026-12-23 | A spec for the second step: models, JSON storage, Library view and Mark next | Numbered requirements, test data, a commit plan and questions I should be able to answer; no code | Used as the plan for the day | None |
| 2026-12-23 | Reviews of my models, repeated after each round of fixes | Problems found by reading and testing the code, such as private constructors, a missing status, a watched count above the total and failed JSON loading; explanations of the causes | Fixed them myself. Kept 0 as "no score yet" instead of the suggested nullable score, and limited invalid values instead of throwing exceptions | `[human] Add library models` |
| 2026-12-23 | Whether the models should notify the view directly | A comparison of plain and notifying models, and of AniTrack with my third course assignment | Chose plain models; the view models will do the notifying | `[human] Add library models` |
| 2026-12-23 | How to write an async storage interface, which was new to me | An explanation with example code for a notes app, not for AniTrack | Used the explanation for the storage interface | `[ai] Add JSON library storage` |
| 2026-12-23 | **Gemini Neon:** To fix JsonLibraryStorage | Code for the JSON storage class | Minor tweaks to the code | `[ai] Add JSON library storage` |
| 2026-12-23 | Reviews of the storage class | Test results: statuses saved as numbers, damaged files crashing, overlapping saves failing, and a temporary file moved while still open; hints for the fixes | Fixed all four. Entries without an anime are now treated as a damaged file | Next storage commit |
| 2026-12-23 | To update this log | The entries for this day, except the parts marked TODO | Used the AI's text and completed the TODO parts | Next log commit |
