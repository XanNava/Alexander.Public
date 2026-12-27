# Core / AI

AI steps and planning, inside the limits the AI service enforces.

Part of Core: a save restarts the Shells once they are idle. Real AI calls cost money: test with fakes.

## Features

- A Worker's AI step: one answer, or a tool loop with file tools kept inside the step's folders
- Permissions for internal and external changes, with undo
- Compacting long conversations
- Plain language to a reviewed list of commands

## Files

| File | What is in it |
|---|---|
| `Core.AiAsker.cs` | `AiAsker` (`IAiAsker`): `AskAsync`, `AskConversationAsync` |
| `Core.AiFileTools.cs` | `AiFileTools`: the tools, `Roots`, `RunAsync` |
| `Core.Ai.File.Changes.cs` | making and changing files, running, input, `Undo` |
| `Core.AiFilePermissions.cs` | `AiScope`, `AiFilePermissions` |
| `Core.AiCompaction.cs` | `AiCompactor`: autocompact at a token count |
| `Core.CommandPlanner.cs` | `CommandPlanner`: `DescribeAsync`, `PlanAsync` |

## Finding things

| Looking for | Go to |
|---|---|
| an AI step wrote outside its folder | `Core.AiFileTools.cs` (`Roots`), `Core.AiFilePermissions.cs` |
| undo an AI change | `Core.Ai.File.Changes.cs` |
| image or media token size | `Core.Ai.File.Changes.cs` |
| which commands the planner may use | `Core.CommandPlanner.cs` (`Allowed`, `Exclusion`) |
| spending limits, providers | not here: `Alexander\Services\AI\` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
