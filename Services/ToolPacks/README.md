# Alexander.Service / ToolPacks

Completion for other programs, learned from their `--help`.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

## Features

- `/tool learn`, `list`, `show`, `remove`
- Packs are plain JSON in `%AppData%\Alexander\toolpacks`
- Completion only: the program itself runs the command

## Files

| File | What is in it |
|---|---|
| `ToolPacks.ToolPackCommandLayer.cs` | the `/tool` commands |
| `ToolPacks.ToolPackLearner.cs` | run a program's help, page by page |
| `ToolPacks.HelpTextParser.cs` | one help page into subcommands and flags |
| `ToolPacks.ToolPackStore.cs` | `ToolPack`, `IToolPackStore` |
| `ToolPacks.ToolPackCompleter.cs` | completion for a typed command line |
| `ToolPacks.ServiceCollectionExtensions.cs` | `AddAlexanderToolPacks` |

## Finding things

| Looking for | Go to |
|---|---|
| `?git` completions are missing or wrong | `ToolPacks.HelpTextParser.cs`, `ToolPacks.ToolPackCompleter.cs` |
| who asks for completions | `Alexander\Platform\Core\Terminal\Core.SystemShell.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
