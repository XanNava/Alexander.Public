# Alexander.Service / Automation

Folder workers: a command run on a timer or when files change.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

## Features

- `/service list`, `create`, `start`, `stop`, `remove`
- Kinds: `repeat` and `watch`
- Definitions saved inside the folder they work on (`.alexander\services`)
- A Folder services window

## Files

| File | What is in it |
|---|---|
| `Automation.AutomationCommandLayer.cs` | `/service` commands |
| `Automation.ServiceRegistry.cs` | `ServiceRegistry`: what is running, `StartAsync`, `StopAllAsync` |
| `Automation.IFolderService.cs` | `IFolderService`, `ServiceDefinition`, `ServiceStatus` |
| `Automation.RepeatingCommandService.cs` | the `repeat` kind |
| `Automation.FileWatcherService.cs` | the `watch` kind (FileSystemWatcher) |
| `Automation.AutomationStatusView.cs` | the Folder services window; the example to copy for a service view |
| `Automation.AutomationWorkerSource.cs` | the workers as hosts list them |
| `Automation.ServiceCollectionExtensions.cs` | `AddAlexanderFolderServices` |

## Finding things

| Looking for | Go to |
|---|---|
| add a new worker kind | an `IFolderService`, registered in `Automation.ServiceCollectionExtensions.cs` |
| where a definition is saved | `Automation.IFolderService.cs`, `Automation.AutomationCommandLayer.cs` |
| a worker does not stop | `Automation.ServiceRegistry.cs` |
| a `.wrk` worker (steps, AI) | not here: `Alexander.Private\Alexander.Gui.Panels\Workers\` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
