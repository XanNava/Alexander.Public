# Shell / Console

The Shell run by a person at a console.

Part of the Shell: a change is taken at that Shell's next start.

## Features

- The line editor with ghost text, Tab, history
- Reading a secret without showing it

## Files

| File | What is in it |
|---|---|
| `Shell.ConsoleCompletion.cs` | `ConsoleLineReader.ReadLine` |
| `Shell.ConsoleSecret.cs` | `ConsoleSecret.Read` |

## Finding things

| Looking for | Go to |
|---|---|
| key handling, cursor, completion drawing | `Shell.ConsoleCompletion.cs` |
| where completions come from | `Alexander\Platform\Core\Commands\Core.CommandTrie.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
