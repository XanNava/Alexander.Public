# Alexander.Contracts

The types that both sides of a reload agree on. The Shell holds Core only as an `IDT`, and a service plugs into Core only
as an `IServiceCommandLayer`; both interfaces, and the plain data that travels with them, are defined here.

| | |
|---|---|
| Project file | `Alexander.IDT.csproj` (the file kept its old name; the assembly did not) |
| Assembly | `Alexander.Contracts` (net8.0) |
| References | nothing |
| Level | 0, contracts (see `LAYERS.md` in the folder above both solutions) |
| Loaded by | the Shell, once, into the default load context; Core's context borrows it |
| Changing it costs | a Shell restart: the Shell holds the one copy, so a reloaded Core can't bring a new one (the Shell's source watcher says so and stops reloading; the GUI restarts the Shells by itself once they are idle) |

## Why it is its own assembly

Core is loaded from bytes into a collectible `AssemblyLoadContext` and thrown away on every `/rebuild`. A type is the same
type on both sides of that boundary only if both sides get it from the same place, and `PluginLoadContext` hands Core the
Shell's copy of `Alexander.Contracts` (and `Alexander.Graphics`) instead of loading a second one. That is why the assembly
name must stay `Alexander.Contracts`: the Shell shares it by name.

## Folders

Only the entry points and main contracts are loose in this folder. Each folder below has a `README.md` with its
files, its features and a **Finding things** table. File names did not change when they moved, so a search by name works.

| Folder | What is in it |
|---|---|
| [Core](Core/README.md) | what a Core generation offers its host |
| [Commands](Commands/README.md) | what a service implements to add commands |
| [AI](AI/README.md) | the AI requests a host can make |

| Looking for | Go to |
|---|---|
| a Core generation as a whole | `IDT.cs` (top) |

**Found something while searching?** If you had to search for something and these tables didn't lead you to it,
add a row where you would have looked first (that folder's `README.md`, under **Finding things**) before you finish:
the words you searched with, and the file that had the answer. Fix any line that turned out wrong.

## What is in it

Two namespaces live in the one assembly. Files start with `IDT.`.

| File | Namespace | What it holds |
|---|---|---|
| `IDT.cs` | `Alexander.Contracts` | `IDT`: a Core generation, `ICoreLifecycle` plus `ICoreInteraction` |
| `Core\IDT.ICoreLifecycle.cs` | `Alexander.Contracts` | `StartAsync` (called once after a load, also after a reload) and `IAsyncDisposable` |
| `Core\IDT.ICoreInteraction.cs` | `Alexander.Contracts` | `PromptLabel`, `GetCompletions(input)` (synchronous, called on every keystroke), `HandleInputAsync(line)` |
| `Core\IDT.DtResult.cs` | `Alexander.Contracts` | `DtAction` (`Continue`, `Exit`, `Rebuild`) and `DtResult` with its three factory methods |
| `Core\IDT.ICoreCalls.cs` | `Alexander.Contracts` | named calls: `CallNames`, `CallAsync(name, payloadJson)`, JSON in and out |
| `Core\IDT.ISessionInfo.cs` | `Alexander.Contracts` | `CurrentFolder` and `ActiveLayer`, read-only, for a host to show and save |
| `Core\IDT.IServiceWorkerSource.cs` | `Alexander.Contracts` | `ServiceWorkerInfo` and `IServiceWorkerSource`: the running folder workers |
| `AI\IDT.IAiAsker.cs` | `Alexander.Contracts` | `AskAsync` (one AI request for a Worker's AI step) and `AiAnswer` |
| `AI\IDT.ICommandPlanner.cs` | `Alexander.Contracts` | `DescribeAsync` / `PlanAsync` and the plan records (`PlannerInfo`, `CommandPlan`, ...) |
| `Core\IDT.IOutputSink.cs` | `Alexander.Contracts` | `IOutputSink` (where a non-console host gets output) and `IGroupOutputSink` (a heading with lines under it) |
| `Commands\IDT.IServiceCommandLayer.cs` | `Alexander.Services.Contracts` | what a service implements to appear as `/<name> ...` |
| `Commands\IDT.CommandDefinition.cs` | `Alexander.Services.Contracts` | `CommandDefinition` and `CommandFlag`: what `/help`, flag checks and completion read |
| `Commands\IDT.ParsedCommand.cs` | `Alexander.Services.Contracts` | `ParsedCommand` (text, flags, bare flags), `ParsedCommand.From(line)`, `CommandValidationException` |
| `Commands\IDT.ICurrentFolder.cs` | `Alexander.Services.Contracts` | the current folder, read-only, with `Resolve(path)` |
| `Commands\IDT.SecretFlags.cs` | `Alexander.Services.Contracts` | `Redact`, `NeedsPrompt`, `Fill` for `--api-key` |

## How the pieces are found

`IDT` is the only thing the Shell must be able to call. Everything else is optional: the Core instance the entry point
returns also implements `ISessionInfo`, `IServiceWorkerSource`, `ICommandPlanner`, `IAiAsker`, `ICoreCalls` and
`IServiceViewProvider` (the last one is in `Alexander.Graphics`), and a host asks with `is`. A host that doesn't care about
one of them never has to know it exists.

`ICoreCalls` is the escape hatch for new capabilities. A panel calls `Host.CallAsync("area.verb", json)`; the GUI sends a
`call` message; the Shell hands it to `ICoreCalls`; Core runs the handler registered under that name. A new capability is
then a Core handler and no change here.

## Command lines

`ParsedCommand.From` splits a line into command words (everything before the first `--`) and flags. A flag is
`--name=value` or `--name value`; a flag with nothing after it, or followed by another flag, is bare: it gets the value
`true` and its name goes in `BareFlags`. A repeated flag, a stray word after the flags, or a name of two characters or less
throws `CommandValidationException`, which the command layer shows as typed. `Required(name)` throws the same exception
for a missing or blank value.

## Secrets

`SecretFlags` is the one place that knows what a secret flag looks like (`--api-key`). Nothing that records a command (the
logs, `.terminal.log`, the echo, the history) may hold the value, so the command goes through `Redact` first; a bare
`--api-key` makes the front end ask for the value, hidden, and `Fill` puts it in just before the command runs.
`--api-key-env` names an environment variable and is left alone.

The GUI cannot reference this assembly, so it keeps a copy of the same patterns in `Gui.Secrets.cs`. Change one and you
change the other.

## Rules for changing it

- **Adding a member to an interface breaks every implementer.** Prefer a new optional interface that the host finds with
  `is`, a default interface method (as `IServiceCommandLayer.HandleTextAsync` and `ICurrentFolder.Resolve` do), or a named
  call.
- Keep it to interfaces and plain data. Behaviour belongs in Core, a service or Shared.
- Keep it free of references. Everything above it depends on it.
- A change here needs the Shells restarted. A change in Core, Shared or Services can instead be taken in by reloading Core
  (`/rebuild --confirm`, or the Shell's own watcher).
