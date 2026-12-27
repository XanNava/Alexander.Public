# Core / State

The little Core keeps between commands.

Part of Core: a save restarts the Shells once they are idle.

## Features

- Which layer has control
- The current folder, per Shell
- Undo history (a `/rebuild` empties it)
- The version file

## Files

| File | What is in it |
|---|---|
| `Core.ActiveLayerState.cs` | `ActiveLayerState.Current` |
| `Core.CurrentFolderState.cs` | `CurrentFolderState`; `ALEXANDER_SHELL_FOLDER` |
| `Core.UndoHistory.cs` | `UndoHistory`, `UndoStep` |
| `Core.VersionStore.cs` | `VersionStore`: `version.xml` |

## Finding things

| Looking for | Go to |
|---|---|
| current folder lost after a reload | `Core.CurrentFolderState.cs` |
| what `/undo` can reverse | `Core.UndoHistory.cs` |
| `state.json`, the folder a new Shell starts in | `Alexander\Platform\Shared\Shared.AppState.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
