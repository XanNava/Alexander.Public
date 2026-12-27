# Alexander.Service / Connections

What the Services panel needs from outside the program.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

Nothing secret is ever written under a repo.

## Features

- Secrets kept encrypted under `%AppData%\Alexander\connections`
- Internet health without any login
- Local router adapters (local addresses only)
- The receiver for the Chrome page reader (off until a token exists)

## Files

| File | What is in it |
|---|---|
| `Connections.Vault.cs` | `ConnectionVault`, `ConnectionConfig`: one protected file per secret |
| `Connections.Net.cs` | `NetCheck`: ping the gateway and public addresses, `net-history.json` |
| `Connections.Router.cs` | `ILocalRouter` and the router kinds |
| `Connections.PageData.cs` | `PageDataReceiver`, page profiles, `PageDataFilter.Clean`, `pagedata-token.json` |
| `Connections.Registration.cs` | `AddAlexanderConnections` |

## Finding things

| Looking for | Go to |
|---|---|
| "is the internet up" | `Connections.Net.cs` |
| a field the page reader drops | `Connections.PageData.cs` (`PageDataFilter.Clean`); change `filter.js` and `reader.js` with it |
| `router.*`, `pagedata.*` calls | `Alexander\Platform\Core\Calls\Core.ConnectionCalls.cs` |
| the tabs that show this | `Alexander.Private\Alexander.Gui.Panels\Services\Tabs\` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
