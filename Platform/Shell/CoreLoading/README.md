# Shell / CoreLoading

Building Core, loading it from bytes, and swapping it while the Shell runs.

Part of the Shell: a change is taken at that Shell's next start.

## Features

- A collectible load context per Core build
- Watching sources and reloading on save
- A lock so two Shells never build at once

## Files

| File | What is in it |
|---|---|
| `Shell.CoreHost.cs` | `CoreHost`: `LoadAsync`, `SwapAsync`; `ALEXANDER_LEAK_CHECK` |
| `Shell.PluginLoadContext.cs` | which assemblies Core shares with the Shell |
| `Shell.CoreSourceWatcher.cs` | a settled burst of saves; swappable or not |
| `Shell.CoreBuildLock.cs` | `CoreBuildLock.AcquireAsync` |

## Finding things

| Looking for | Go to |
|---|---|
| Core does not reload, or the old one stays in memory | `Shell.CoreHost.cs`, `Shell.PluginLoadContext.cs` |
| which folders reload by themselves | `Shell.CoreSourceWatcher.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
