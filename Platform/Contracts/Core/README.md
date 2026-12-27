# Contracts / Core

What a Core generation offers its host (namespace `Alexander.Contracts`).

Part of Contracts (level 0): a save restarts every Shell. Contracts references nothing.

## Features

- Lifecycle and interaction
- Named calls
- Output sink, session info, running workers

## Files

| File | What is in it |
|---|---|
| `IDT.ICoreLifecycle.cs` | `ICoreLifecycle`: `StartAsync`, dispose |
| `IDT.ICoreInteraction.cs` | `ICoreInteraction`: prompt, completions, a line of input |
| `IDT.ICoreCalls.cs` | `ICoreCalls`: named calls |
| `IDT.DtResult.cs` | `DtAction`, `DtResult` |
| `IDT.ISessionInfo.cs` | `ISessionInfo`: current folder, active layer |
| `IDT.IOutputSink.cs` | `IOutputSink`, `IGroupOutputSink` |
| `IDT.IServiceWorkerSource.cs` | `IServiceWorkerSource`, `ServiceWorkerInfo` |

## Finding things

| Looking for | Go to |
|---|---|
| `IDT` itself | `..\IDT.cs` |
| `DtAction.Rebuild`, what the Shell does after a line | `IDT.DtResult.cs` |
| running repeat and watch workers in the GUI | `IDT.IServiceWorkerSource.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
