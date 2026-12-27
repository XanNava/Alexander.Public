# Core / Terminal

Where command output goes, the per-folder log, and `?` system commands.

Part of Core: a save restarts the Shells once they are idle.

## Features

- In-process PowerShell for `?` input
- `.terminal.log` in the folder a command ran in, secrets scrubbed
- Output to the GUI instead of a console

## Files

| File | What is in it |
|---|---|
| `Core.SystemShell.cs` | `SystemShell`: `WarmUp`, `ExecuteAsync`, completions |
| `Core.TerminalLog.cs` | `TerminalLog`, `RecordingOutputWriter`, `Scrub` |
| `Core.SinkOutputWriter.cs` | `SinkOutputWriter`: output for a host |

## Finding things

| Looking for | Go to |
|---|---|
| `.terminal.log`, `ALEXANDER_TERMINAL_LOG`, `_DAYS` | `Core.TerminalLog.cs` |
| PowerShell, `?` commands, tool packs on PATH | `Core.SystemShell.cs` |
| output missing in the GUI | `Core.SinkOutputWriter.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
