# Contracts / Commands

What a service needs to add commands (namespace `Alexander.Services.Contracts`).

Part of Contracts (level 0): a save restarts every Shell. Contracts references nothing.

## Features

- The service command layer interface
- Command definitions and parsing
- Secret flags

## Files

| File | What is in it |
|---|---|
| `IDT.IServiceCommandLayer.cs` | `IServiceCommandLayer` |
| `IDT.CommandDefinition.cs` | `CommandDefinition`, `CommandFlag` |
| `IDT.ParsedCommand.cs` | `ParsedCommand.From`, `Required`, `CommandValidationException` |
| `IDT.ICurrentFolder.cs` | `ICurrentFolder.Resolve` |
| `IDT.SecretFlags.cs` | `SecretFlags`: `Redact`, `NeedsPrompt`, `Fill` |

## Finding things

| Looking for | Go to |
|---|---|
| how a command line is split into flags | `IDT.ParsedCommand.cs` |
| hide a key from logs | `IDT.SecretFlags.cs`; the GUI's copy is `Alexander.Gui\Shells\Gui.Secrets.cs`: change both |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
