# Explorer Manager (C#)

Routes "open this folder" requests to File Explorer using per-folder-group rules:
open in a new tab of the group's window, reuse the group's tab, or open a new window.

## Open in Visual Studio

Open `ExplorerManager.sln` in Visual Studio 2022 (17.8 or newer, with the ".NET desktop development" workload).
The run button's dropdown has debug profiles (`serve`, `list`, `open`, `group list`); edit them in
Project > Properties > Debug.

To get a single exe: right-click the project > Publish > FolderProfile > Publish.
Output: `ExplorerManager\bin\Release\publish\explorer-manager.exe`.

## Build from the command line

Requires the .NET 8 SDK on Windows.

```
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

Result: `bin\Release\net8.0-windows\win-x64\publish\explorer-manager.exe`
(add `--self-contained true` if the target PCs don't have the .NET 8 runtime).

## Use

```
explorer-manager group add Projects "D:\Projects" --mode tab
explorer-manager group add Photos "E:\Photos" --mode navigate
explorer-manager default --mode new_window
explorer-manager serve          (put a shortcut to this in shell:startup)
explorer-manager open "D:\Projects\app\src"
explorer-manager list
```

Other programs just run `explorer-manager.exe open "<folder>"` instead of `explorer.exe "<folder>"`.

Files live in `%APPDATA%\ExplorerManager\`: `config.json` (rules, reread on every request),
`state.json` (last window per group, window MRU), `manager.log`.

## config.json

```json
{
  "default": { "mode": "new_window", "focus_if_open": true, "avoid_group_windows": true },
  "groups": [
    { "name": "Projects", "root": "D:\\Projects", "mode": "tab" },
    { "name": "ClientX",  "root": "D:\\Projects\\ClientX", "mode": "new_window", "focus_if_open": false }
  ]
}
```

The longest matching root wins, so `ClientX` overrides `Projects` for its own subfolders.

## In Alexander

In Alexander this folder is the `/explorer` service: it opens folders in File Explorer by per-group rules (Windows).

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

### Features

- `/explorer open`, `list`, `groups`, `group add`, `group remove`, `default`, `track`
- Focus a tab, open a new tab, navigate a tab or open a window
- Shell COM calls kept on one STA thread

### Files

| File | What is in it |
|---|---|
| `Explorer.ExplorerCommandLayer.cs` | the `/explorer` commands |
| `Explorer.ExplorerManager.cs` | the decision: `Open`, `List` |
| `Explorer.ExplorerShell.cs` | windows and tabs through Shell COM |
| `Explorer.ExplorerHost.cs` | `ExplorerHost`: the STA thread, tracking |
| `Explorer.Config.cs` | rules and state: `config.json`, `state.json` |
| `Explorer.Native.cs` | user32 and COM interfaces |
| `Explorer.ServiceCollectionExtensions.cs` | `AddAlexanderExplorer` |

### Finding things

| Looking for | Go to |
|---|---|
| which window a folder opens in | `Explorer.Config.cs` (`Resolve`), `Explorer.ExplorerManager.cs` |
| a tab is not found or not focused | `Explorer.ExplorerShell.cs` |
| the standalone app's build and use | the top of this README |

### Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
