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
| 2026-12-23 | Reviews of the storage class | Test results: statuses saved as numbers, damaged files crashing, overlapping saves failing, and a temporary file moved while still open; hints for the fixes | Fixed all four. Entries without an anime are now treated as a damaged file | `[human] Handle damaged files and safe saving in storage` |
| 2026-12-23 | To update this log | The entries for this day, except the parts marked TODO | Used the AI's text and completed the TODO parts | `[ai] Update AI usage log` |
| 2026-12-23 | What the MVVM base classes do, and whether I could use the ones from the course template | An explanation of `RelayCommand` and which parts needed changing | Used the course classes and fixed the namespace and nullability warnings | `[human] Add MVVM base classes from course template` |
| 2026-12-23 | How a card can save the whole library, and how view models get what they need | Explanations with example code for a to-do app, not for AniTrack | Applied the same patterns: the card receives a save method, and `App` creates the storage and view models | `[human] Add library entry view model`, `[human] Add library and main view models`, `[human] Create view models at startup` |
| 2026-12-23 | Reviews of my view models, repeated after each round of fixes | Test results: a freeze at startup, missing notifications, a collection the window could not bind to; explanations of the causes | Fixed them myself. Kept the half-full progress bar for shows with an unknown total, instead of hiding it as suggested | `[human] Add library entry view model`, `[human] Add library and main view models` |
| 2026-12-23 | Why titles and covers did not show in the library list | The causes: wrong binding paths and a typo in my test file; layout suggestions | Fixed the bindings, button and row width. Postponed the new card layout to the styling step | `[human] Show library titles in main window`, `[human] Add LibraryView with show cards` |
| 2026-12-24 | A bigger example library for testing | `samples/library.json` with 17 entries; show data from AniList, made-up progress and scores | Used the AI's file | `[ai] Add sample library` |
| 2026-12-24 | What to do after I found that the public Jikan API had been discontinued | A test of two replacements, Tenrai and jikan-edge, and a recommendation to use Tenrai because it keeps Jikan's format | Chose Tenrai; used the AI's README text about the change | `[ai] Document switch from Jikan to Tenrai` |
