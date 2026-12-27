# Alexander.Service / Desktop

The applications that have a window now (Windows).

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

## Features

- A list with the front application first
- Whether a process is running
- Other modules can add a note to a row

## Files

| File | What is in it |
|---|---|
| `Desktop.Facade.cs` | `IDesktop` (`Apps`, `IsRunning`), `DesktopApp`, `IDesktopAnnotator`, `AddAlexanderDesktop` |

## Finding things

| Looking for | Go to |
|---|---|
| `desktop.apps`, the terminal's `[app]` group | `Alexander\Platform\Core\Calls\Core.DesktopCall.cs` |
| a note on an application's row | `IDesktopAnnotator`; example `..\Nightreign\Nightreign.Workers.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
