# Shared / Router

Several Alexander on one computer without fighting over ports.

The GUI compiles these files in as links (`Alexander.Gui.csproj`), so a change reaches both the Shells and, after a restart, the GUI.

## Features

- Each instance registers a name and port in `%AppData%\Alexander\instances`
- One holds the well-known port and forwards by `X-Alexander-Instance`

## Files

| File | What is in it |
|---|---|
| `Shared.Router.Registry.cs` | `RouterNames`, `InstanceRegistry`, `InstanceLease` |
| `Shared.Router.Proxy.cs` | `ReverseProxy`, `RouteOptions` |
| `Shared.Router.FrontDoor.cs` | `FrontDoor`: holds the port, hands it over |

## Finding things

| Looking for | Go to |
|---|---|
| `ALEXANDER_INSTANCE`, instance names | `Shared.Router.Registry.cs` |
| port 47610, "address already in use" | `Shared.Router.FrontDoor.cs` |
| tests | `..\tests\router\` (build a copy of the tree, never in place) |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
