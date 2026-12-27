# Alexander.Service / Database

The little database in one file (`.adb`): tables, rows, references, SQL and text search.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

## Features

- SQL: SELECT, INSERT, UPDATE, DELETE, CREATE and DROP TABLE, joins, grouping
- Scored text search over every table
- Key links, attachments and row history
- A save keeps the previous file as `.bak`

## Files

| File | What is in it |
|---|---|
| `Database.Model.cs` | `DbDatabase`, `DbTable`, `DbColumn`, `DbRow`: how a value is read, shown, compared |
| `Database.Engine.cs` | changing tables, columns and rows while keeping references whole (`OnReferenced`) |
| `Database.Store.cs` | the file, and `DatabaseService`: `Load`, `Save`, `Resolve` |
| `Database.Calls.cs` | the `db.*` calls, JSON in and out (`CallNames`) |
| `Database.History.cs` | row versions in `<file>.history` |
| `Database.Keys.cs` | key links and attachments |
| `Database.Search.cs` | text search: phrases, `column:value`, ranges, wildcards, fuzzy |
| `Database.Sql.cs` | `SqlLexer` and the parser |
| `Database.Sql.Runner.cs` | `SqlRunner`: running a parsed statement |
| `Database.Sample.cs` | the demo shop |
| `Database.Registration.cs` | `AddAlexanderDatabase` |

## Finding things

| Looking for | Go to |
|---|---|
| what a `db.*` call takes or returns | `Database.Calls.cs` |
| add a `db.*` call | `Database.Calls.cs` (`CallNames`) |
| an SQL word is not understood | `Database.Sql.cs`, then `Database.Sql.Runner.cs` |
| delete refused because rows point at it | `Database.Engine.cs` |
| undo a row, `db.row.history`, `db.changes` | `Database.History.cs` |
| the panel | `Alexander.Private\Alexander.Gui.Panels\Database\` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
