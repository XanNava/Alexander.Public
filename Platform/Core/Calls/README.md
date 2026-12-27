# Core / Calls

Named calls: how a panel reaches Core (`Host.CallAsync("area.verb", json)`).

Part of Core: a save restarts the Shells once they are idle.

## Features

- `ai.ask`, `ai.step`, `ai.chat`, `ai.budget`, `calls.list`
- Connections: `ai.usage`, `router.*`, `net.check`, `pagedata.*`
- Database: `db.*`
- `terminal.group`, `desktop.apps`, `settings.views`

## Files

| File | What is in it |
|---|---|
| `Core.Calls.cs` | `ICallHandler`, `CallDispatcher`, `calls.list` and the `ai.*` calls |
| `Core.ConnectionCalls.cs` | the Services panel's calls, `AddAlexanderConnectionCalls` |
| `Core.DatabaseCalls.cs` | `db.*`, `AddAlexanderDatabaseCalls` |
| `Core.DesktopCall.cs` | `desktop.apps` |
| `Core.TerminalGroup.cs` | `terminal.group`: a block of output in the command window |
| `Core.ViewSettingsCall.cs` | `settings.views` |

## Finding things

| Looking for | Go to |
|---|---|
| add a call | a class `XCallHandler : ICallHandler`, registered in `..\Core.ServiceCollectionExtensions.cs` |
| what each `db.*` call takes | top of the database module in `Alexander\Services\Database\` |
| "unknown call" from a panel | `Core.Calls.cs` (`CallDispatcher`) |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
