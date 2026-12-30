# Cognitive walkthrough

**Version:** commit `a151400`. "Before" describes the app before the fix, "now" the current version.

**Use of AI:** The walkthrough was assisted by AI. 

## User and scenario

**User:** Eva, 21, watches anime and keeps her progress in a notes app. She uses a computer every day, but has never seen AniTrack.

**Task:** She has seen the first 3 episodes of *Bocchi the Rock!* at a friend's place. She wants to add the show, save her progress, and later finish and rate it.

**Start:** The app has just been opened for the first time, and the library is empty.

## Questions

1. Will the user want to do this step?
2. Will the user notice that the control is there?
3. Will the user understand that the control does what they want?
4. After the action, will the user see that it worked?

## Steps

| Step | Q1: wants it | Q2: notices it | Q3: understands it | Q4: sees the result | Problem |
|---|---|---|---|---|---|
| 1. Open Search | **Before: no.** "The library is empty." didn't say what to do next. **Now: yes**, the message tells her to open Search | Yes, there are only two pages | **Partly.** The library also has a text box at the top without a visible label, so she may type the title there | Yes, Search is highlighted and the page changes | P1 (fixed), P2 |
| 2. Find the show | Yes | Yes, the box and the Search button are at the top | **Before: partly.** The page was empty and didn't say what to type. **Now: yes**, a message says to search by title | Yes, covers, titles, episodes and years appear; the right show is first | P3 (fixed) |
| 3. Add it with + | Yes | Yes, every cover has a + | Yes, + is a common sign for adding, and the tooltip says "Add to Library" | **No.** The + only turns gray | P4 |
| 4. Open its details in the library | **Before: partly.** Nothing said that a show has details. **Now: yes**, the right side says "Select a show to view details" | Yes, the card is the only thing on the page | **Before: partly.** The right side was empty. **Now: yes**, the message says to select a show | Yes, the card is highlighted and the details appear | P5 (fixed) |
| 5. Mark episodes 1-3 | Yes | Yes, the numbers 1-12 are visible | **Before: no.** Nothing said that a number can be clicked, or that clicking 3 also marks 1 and 2. **Now: yes**, a hint above the episodes says it | Yes, 1-3 turn green, the card shows 3/12, and the status changes to Watching | P6 (fixed) |
| 6. Understand the episode colors | Yes | Yes | **Before: no.** Five colors had no explanation. **Now: yes**, if she holds the mouse over an episode | Yes, the tooltip names the state | P7 (fixed) |
| 7. Finish and rate it | Yes | Yes, "Finished! How would you rate it?" appears above the score | Yes, the score box says "Not Rated" and is right below the question | Yes, the question disappears and the score is shown | None |

*Bocchi the Rock!* has no filler or recap episodes. For step 6, the states of episodes 2, 8, 9 and 10 were set by hand for the pictures, so that all the colors can be seen.

## Problems

| No. | Problem | Severity | Fix (or suggestion) | State |
|---|---|---|---|---|
| P1 | The empty library didn't say what to do next | High: it's the first thing every new user sees | The message "Your library is empty. Open Search to add your first show." | Fixed in `2b517f4` |
| P2 | The filter box in the library has no visible label, only a tooltip, and can be confused with the search for new shows | Medium | A placeholder: "Filter by title..." | Known issue |
| P3 | The Search page was empty at the start and didn't say what to type | Low | The message "Search for an anime by title to add it to your library." | Fixed in `a151400` |
| P4 | Adding a show gives almost no feedback | High: the user can't be sure that it worked | Change the + to a check mark, with the tooltip "In your library" | Known issue, not fixed because of time |
| P5 | The right side was empty until a show was selected | Low | The message "Select a show to view details" | Fixed in `2b517f4` |
| P6 | Nothing said that episodes can be clicked, or that a click marks all the episodes before it | High | The hint "Click: Watched up to here · Right-click: Skip" | Fixed in `ca4aa7d` |
| P7 | The episode colors had no explanation, and color was the only sign of an episode's state | Medium | A tooltip with the state, such as "Watched" or "Filler" | Fixed in `ca4aa7d` |

## Screenshots

**P1 and P5:** the first start, before

![First start before](walkthrough/1-empty-before.png)

**P1 and P5:** the first start, after

![First start after](walkthrough/1-empty-after.png)

**P2:** the filter box at the top of the library has no visible label (also in the pictures above)

**P3:** the Search page before the first search, before

![Search page before](walkthrough/2-search-before.png)

**P3:** the Search page before the first search, after

![Search page after](walkthrough/2-search-after.png)

**P4:** after adding the first show, only its + is gray

![After adding a show](walkthrough/3-added.png)

**P5:** a library with a show, before

![Library before](walkthrough/4-library-before.png)

**P5:** a library with a show, after

![Library after](walkthrough/4-library-after.png)

**P6 and P7:** before

![Episodes before](walkthrough/5-episodes-before.png)

**P6:** after, with the hint above the episodes

![Episodes after](walkthrough/5-episodes-after.png)

**P7:** after, with the mouse over episode 8

![Tooltip on an episode](walkthrough/6-tooltip-after.png)

**Step 7:** the show is finished

![Finished](walkthrough/7-finished.png)
