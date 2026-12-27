# Alexander.Service / PackageScan

Checking a panel package before the GUI will build it.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

## Features

- `/package scan`, `install`, `trust`, `list`, `remove`
- Fixed rules first, then an AI review (it costs money)
- Writes `trust.json`, which the GUI reads

## Files

| File | What is in it |
|---|---|
| `PackageScan.CommandLayer.cs` | the `/package` commands |
| `PackageScan.Files.cs` | a package's files, its fingerprint, `trust.json` |
| `PackageScan.Rules.cs` | `PackageRules`: notes, confirm with `--accept-risk`, block |
| `PackageScan.Ai.cs` | `PackageAiReview`: the AI verdict |
| `PackageScan.Register.cs` | writing approvals and registrations, `AddAlexanderPackageScan`; `ALEXANDER_PACKAGES` |

## Finding things

| Looking for | Go to |
|---|---|
| "this package hasn't been scanned" | `/package install --path=...`; the check is `Alexander.GUI\Alexander.Gui\HotLoading\Gui.PackageTrust.cs` |
| change what the fingerprint covers | `PackageScan.Files.cs` and `Gui.PackageTrust.cs`: change both |
| a finding blocks a package | `PackageScan.Rules.cs` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
