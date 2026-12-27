using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Alexander.Services.Database;

// What changed in a database's rows, and when: kept beside the file as <file>.history, one change a line, so that a row can be
// put back as it was (db.row.history) and whoever holds a copy can be sent only what changed since (db.changes), not the whole
// database again. Every write that changes rows takes the next version number. Line:
//   {"v":4,"at":"..","table":"T","id":3,"op":"add|change|remove","was":{..},"values":{..}}      or   {"v":5,"at":"..","op":"reset"}
// "reset": the database was made again as a whole (db.load, a new file over it): a copy older than that has to be read again.
// Only what goes through this service is recorded (a file edited by hand is not). The oldest changes are let go past MaxBytes.
// Old and deleted values stay in the file until then.
public sealed partial class DatabaseService {
	private const long MaxHistoryBytes = 4 * 1024 * 1024;

	private static readonly JsonSerializerOptions HistoryJson = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

	public static string HistoryOf(string path) => path + ".history";

	// The rows as they are now: table -> id -> values. Taken before a change, to compare after it.
	private static Dictionary<string, Dictionary<long, Dictionary<string, object?>>> Snapshot(DbDatabase db) {
		var tables = new Dictionary<string, Dictionary<long, Dictionary<string, object?>>>(StringComparer.OrdinalIgnoreCase);

		foreach (var table in db.Tables) {
			var rows = new Dictionary<long, Dictionary<string, object?>>(table.Rows.Count);

			foreach (var row in table.Rows) {
				var values = new Dictionary<string, object?>(StringComparer.Ordinal);

				foreach (var column in table.Columns) {
					if (row.Get(column.Name) is { } value) {
						values[column.Name] = value;
					}
				}

				rows[row.Id] = values;
			}

			tables[table.Name] = rows;
		}

		return tables;
	}

	// Writes down the rows that differ between the two, under one new version number. Never fails the change itself.
	private static void RecordChanges(string path, Dictionary<string, Dictionary<long, Dictionary<string, object?>>> before, DbDatabase db) {
		var after = Snapshot(db);
		var changes = new List<JsonObject>();

		foreach (var (table, rows) in after) {
			before.TryGetValue(table, out var old);

			foreach (var (id, values) in rows) {
				if (old is null || !old.TryGetValue(id, out var was)) {
					changes.Add(Change(table, id, "add", null, values));
				}
				else if (was.Count != values.Count || was.Any(pair => !values.TryGetValue(pair.Key, out var now) || !Equals(pair.Value, now))) {
					changes.Add(Change(table, id, "change", was, values));
				}
			}
		}

		foreach (var (table, rows) in before) {
			after.TryGetValue(table, out var now);

			foreach (var (id, was) in rows) {
				if (now is null || !now.ContainsKey(id)) {
					changes.Add(Change(table, id, "remove", was, null));
				}
			}
		}

		if (changes.Count > 0) {
			Append(path, changes);
		}

		static JsonObject Change(string table, long id, string op, Dictionary<string, object?>? was, Dictionary<string, object?>? values) {
			var change = new JsonObject { ["table"] = table, ["id"] = id, ["op"] = op };

			if (was is not null) {
				change["was"] = Json(was);
			}

			if (values is not null) {
				change["values"] = Json(values);
			}

			return change;
		}

		static JsonObject Json(Dictionary<string, object?> values) {
			var json = new JsonObject();

			foreach (var (name, value) in values) {
				json[name] = DbValue.ToJson(value);
			}

			return json;
		}
	}

	// The database was made again as a whole. Nothing to say where nothing was ever recorded.
	private static void ResetHistory(string path) {
		if (File.Exists(HistoryOf(path))) {
			Append(path, [new JsonObject { ["op"] = "reset" }]);
		}
	}

	// Callers hold the file's lock.
	private static void Append(string path, IReadOnlyList<JsonObject> changes) {
		var history = HistoryOf(path);

		try {
			var version = Newest(Lines(path)).FirstOrDefault() is { } last ? VersionOf(last) + 1 : 1;
			var at = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
			var text = new StringBuilder();

			foreach (var change in changes) {
				var line = new JsonObject { ["v"] = version, ["at"] = at };

				foreach (var (key, value) in change) {
					line[key] = value?.DeepClone();
				}

				text.Append(line.ToJsonString(HistoryJson)).Append('\n');
			}

			File.AppendAllText(history, text.ToString());

			if (new FileInfo(history).Length > MaxHistoryBytes) {
				Trim(history);
			}
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
			// A history with a hole in it would mislead whoever follows it: without one, they read the database again.
			try {
				File.Delete(history);
			}
			catch (Exception inner) when (inner is IOException or UnauthorizedAccessException) {
				// The change itself is saved; only its record is lost.
			}
		}
	}

	// Lets the oldest half go, whole versions at a time.
	private static void Trim(string history) {
		var lines = File.ReadAllLines(history);
		var from = lines.Length / 2;

		while (from < lines.Length && from > 0 && ParseChange(lines[from]) is { } first && ParseChange(lines[from - 1]) is { } previous && VersionOf(first) == VersionOf(previous)) {
			from++;
		}

		// One write bigger than the limit: it stays, so the numbering carries on.
		if (from >= lines.Length) {
			return;
		}

		File.WriteAllLines(history + ".tmp", lines[from..]);
		File.Move(history + ".tmp", history, overwrite: true);
	}

	private static JsonObject? ParseChange(string line) {
		try {
			return JsonNode.Parse(line) as JsonObject is { } change && change["v"] is JsonValue ? change : null;
		}
		catch (JsonException) {
			return null;
		}
	}

	private static long VersionOf(JsonObject change) => (long?)change["v"] ?? 0;

	private static string[] Lines(string path) {
		var history = HistoryOf(path);
		return File.Exists(history) ? File.ReadAllLines(history) : [];
	}

	// Newest first, each parsed only when asked for: a long history costs what is looked at.
	private static IEnumerable<JsonObject> Newest(string[] lines) => Enumerable.Reverse(lines).Select(ParseChange).OfType<JsonObject>();

	// db.row.history: the states a row has been in, oldest first, as far back as is kept.
	private JsonNode RowHistory(string? file, JsonObject payload) {
		var path = Resolve(file);
		var id = Id(payload);

		return Read(path, db => {
			var table = db.RequireTable(Need(payload, "table"));
			var versions = new JsonArray();

			foreach (var change in Lines(path).Select(ParseChange).OfType<JsonObject>()) {
				if ((string?)change["op"] == "reset") {
					versions.Clear();
					continue;
				}

				if ((long?)change["id"] != id || !string.Equals((string?)change["table"], table.Name, StringComparison.OrdinalIgnoreCase)) {
					continue;
				}

				// How it was before the first change that is kept.
				if (versions.Count == 0 && change["was"] is JsonObject was) {
					versions.Add(new JsonObject { ["op"] = "before", ["values"] = was.DeepClone() });
				}

				if (change["values"] is JsonObject values) {
					versions.Add(new JsonObject { ["v"] = VersionOf(change), ["at"] = (string?)change["at"], ["op"] = (string?)change["op"], ["values"] = values.DeepClone() });
				}
			}

			return (JsonNode)new JsonObject { ["table"] = table.Name, ["id"] = id, ["versions"] = versions };
		});
	}

	// db.changes: what changed after version "since". "whole": that can't be said (no "since", older than what is kept, or the
	// database was made again): read the database (db.info, db.rows) and carry on from "version".
	private JsonNode ChangesSince(string? file, JsonObject payload) {
		var path = Resolve(file);
		var since = Whole(payload, "since");

		return Read(path, _ => {
			var lines = Lines(path);
			var latest = Newest(lines).FirstOrDefault() is { } last ? VersionOf(last) : 0;
			var oldest = lines.Select(ParseChange).OfType<JsonObject>().FirstOrDefault() is { } first ? VersionOf(first) : 1;
			// Only what is newer than the caller's copy is parsed, so that asking often stays cheap.
			var newer = since is { } has ? Newest(lines).TakeWhile(change => VersionOf(change) > has).Reverse().ToList() : [];
			var whole = since is not { } from || from > latest || from < oldest - 1 || newer.Any(change => (string?)change["op"] == "reset");
			var changes = new JsonArray();

			if (!whole) {
				foreach (var change in newer) {
					change.Remove("was");
					changes.Add(change);
				}
			}

			return (JsonNode)new JsonObject { ["version"] = latest, ["whole"] = whole, ["changes"] = changes };
		});
	}
}
