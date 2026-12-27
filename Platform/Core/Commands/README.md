# Core / Commands

From a typed line to the code that runs it, and the built-in commands.

Part of Core: a save restarts the Shells once they are idle.

## Features

- Routing between the shell layer and service layers
- Parsing and flag checks
- The command catalog and completion
- Built-ins: files, help, state, rebuild, exit

## Files

| File | What is in it |
|---|---|
| `Core.CommandLayer.cs` | `CommandLayer` (`IDT`): `HandleInputAsync`, `GetCompletions`, the prompt |
| `Core.CommandDispatcher.cs` | parse, find the handler, check flags |
| `Core.CommandCatalog.cs` | `CommandCatalog`, `CommandSections`: the list `/help` prints |
| `Core.CommandTrie.cs` | prefix tree for completion |
| `Core.ICommandHandler.cs` | `ICommandHandler`: `HandledCommands`, `ExecuteAsync` |
| `Core.ServiceLayerHandler.cs` | wraps a service's `IServiceCommandLayer` |
| `Core.CoreCommandHandlers.cs` | `/help`, `/state`, `/version` |
| `Core.FileCommandHandlers.cs` | `/pwd`, `/cd`, `/ls`, `/cat`, `/make`, `/mkdir`, `/rm`, `/copy`, `/move`, `/run`, `/exec`, `/undo` |
| `Core.LifecycleCommandHandlers.cs` | `/exit`, `/quit`, `/rebuild` |

## Finding things

| Looking for | Go to |
|---|---|
| add a built-in command | `Core.CommandCatalog.cs`, then a handler class, registered in `AddAlexanderCommandHandlers` |
| "unknown flag" messages | `Core.CommandDispatcher.cs` |
| tab completion | `Core.CommandTrie.cs`, `Core.CommandLayer.cs` |
| a `/ai` or `/service` command | not here: `Alexander\Services\<Name>\` |
| `?` system commands | `..\Terminal\Core.SystemShell.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
