# Alexander.Service / Nightreign

The game watcher: yes-or-no events read from small squares of the game's picture (Windows).

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

Don't build or test this while the game is running unless at idle priority with one build node.

## Features

- `/game start`, `stop`, `status`, `squares`, `record`, `encode`, `app`, `ai`, `add`, `remove`, `label`, `ask`, `calibrate`, `forget`
- Off until started; no thread at all when off
- Answers remembered, the AI asked only when allowed
- Recording squares and encoding them to video later
- A tab of its own

## Files

| File | What is in it |
|---|---|
| `Nightreign.CommandLayer.cs` | the `/game` commands |
| `Nightreign.Watcher.cs` | `GameEventWatcher`, `IGameEvents`: the watching loop |
| `Nightreign.Watcher.Event.Requests.cs` | the rest of the watcher |
| `Nightreign.Screen.cs` | `IGameScreen`, `ISquareCapture`: finding the game window |
| `Nightreign.RegionCapture.cs` | reading pixels of screen regions |
| `Nightreign.Native.cs` | user32 and Direct3D through COM vtables |
| `Nightreign.Judge.cs` | `IEventJudge`, `AiEventJudge`: the squares shown to the AI |
| `Nightreign.UsageGuard.cs` | stop asking the AI when usage is nearly out |
| `Nightreign.Model.cs` | settings and events: `nightreign-events.json`, `events.log`, `asks.json` |
| `Nightreign.Recorder.cs` | recording format, `recording.json` |
| `Nightreign.Encoder.cs` | the encoder service and ffmpeg |
| `Nightreign.View.cs` | the module's tab and its gear |
| `Nightreign.Workers.cs` | how hosts list the capture and encoder; the note on the game's row |
| `Nightreign.Registration.cs` | `AddAlexanderNightreign`: the only place interfaces are bound to classes |

## Finding things

| Looking for | Go to |
|---|---|
| square size, period, gear settings | `Nightreign.Model.cs` |
| black or empty capture | `Nightreign.RegionCapture.cs`, `Nightreign.Native.cs` |
| paid questions, `/game ai` | `Nightreign.Judge.cs`, `Nightreign.UsageGuard.cs` |
| tests with a made-up screen | implement the interfaces in `Nightreign.Screen.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
