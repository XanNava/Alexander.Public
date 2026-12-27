# Shell / HostMode

The Shell run by the GUI (`--host`): the protocol side.

Part of the Shell: a change is taken at that Shell's next start.

## Features

- JSON lines to and from the GUI
- A command lane and a view lane
- `call`, `ask` and `plan` requests

## Files

| File | What is in it |
|---|---|
| `Shell.HostSession.cs` | `HostSession`: the protocol, views, requests, reload |
| `Shell.Host.Session.Lanes.cs` | the command and view lanes, `ViewHost`, `ForwardingWriter` |

## Finding things

| Looking for | Go to |
|---|---|
| a message type | `Alexander\Platform\Hosting\Hosting.HostProtocol.cs`, then `Shell.HostSession.cs` |
| console output reaching the GUI | `ForwardingWriter` in `Shell.Host.Session.Lanes.cs` |
| the GUI's side | `Alexander.Gui\Shells\Gui.ShellSession.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
