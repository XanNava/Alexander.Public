using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using Alexander.Shared;

namespace Alexander.Core;

// The output writer every handler gets: passes everything on to the real
// one (console or GUI), and also keeps a copy of what the command running
// on this async flow writes, for .terminal.log. A background service's
// later writes - even one the command started - aren't part of it: the
// recording is closed when the command finishes.
public sealed class RecordingOutputWriter(IOutputWriter inner) : IOutputWriter {
	private readonly AsyncLocal<Recording?> current = new();

	public Recording Begin() {
		var recording = new Recording();
		current.Value = recording;
		return recording;
	}

	public void WriteLine(string text = "") {
		inner.WriteLine(text);
		current.Value?.Append(text + Environment.NewLine);
	}

	public void Write(string text) {
		inner.Write(text);
		current.Value?.Append(text);
	}

	public void WriteColored(string text, ConsoleColor color) {
		inner.WriteColored(text, color);
		current.Value?.Append(text);
	}

	public void WriteError(string text) {
		inner.WriteError(text);
		current.Value?.Append(text + Environment.NewLine);
	}

	public sealed class Recording : IDisposable {
		private readonly StringBuilder text = new();
		private bool closed;

		public string Text {
			get {
				lock (text) {
					return text.ToString();
				}
			}
		}

		public void Append(string value) {
			lock (text) {
				if (!closed && text.Length < 200_000) {
					text.Append(value);
				}
			}
		}

		public void Dispose() {
			lock (text) {
				closed = true;
			}
		}
	}
}

// .terminal.log: every command run in a folder, appended to that folder,
// with when, what, and what it printed - the folder's own terminal history.
//
// Because it holds output, it is limited: text shaped like a key or a password
// is hidden; past MaxBytes it becomes .terminal.old.log (the one before that
// goes); ALEXANDER_TERMINAL_LOG_DAYS=<n> also drops entries older than n days
// (unset: age drops nothing), and ALEXANDER_TERMINAL_LOG=off writes none.
public sealed partial class TerminalLog(IAppLog log) {
	public const string FileName = ".terminal.log";
	public const string OldFileName = ".terminal.old.log";
	public const string OffVariable = "ALEXANDER_TERMINAL_LOG";
	public const string DaysVariable = "ALEXANDER_TERMINAL_LOG_DAYS";
	public const long MaxBytes = 5 * 1024 * 1024;

	private const string StampFormat = "yyyy-MM-dd HH:mm:ss";

	// The start of an entry: "[2026-01-31 09:00:00] ".
	[GeneratedRegex(@"^\[(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})\] ", RegexOptions.Multiline)]
	private static partial Regex EntryStart();

	// Keys by their shape, whoever printed them.
	[GeneratedRegex(@"\b(sk-[A-Za-z0-9_-]{16,}|alxr?_[A-Za-z0-9_-]{16,}|gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|AKIA[0-9A-Z]{16}|xox[abprs]-[A-Za-z0-9-]{10,}|eyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,})")]
	private static partial Regex KeyShaped();

	[GeneratedRegex(@"-----BEGIN [A-Z ]*PRIVATE KEY-----[\s\S]*?(-----END [A-Z ]*PRIVATE KEY-----|\z)")]
	private static partial Regex PrivateKey();

	// "password=x", "token: x", "--secret x", "Authorization: Bearer x": the name stays, the value goes.
	[GeneratedRegex("""(?<name>(--(password|token|secret|passphrase)(=|\s+)|\b(password|passwd|pwd|secret|token|api[_-]?key|client[_-]?secret)["']?\s*[=:]\s*|\bBearer\s+))(?!--|\(hidden\))(?<value>"[^"\r\n]{3,}"|'[^'\r\n]{3,}'|[^\s"',;]{6,})""", RegexOptions.IgnoreCase)]
	private static partial Regex NamedSecret();

	public static string Scrub(string text) {
		text = PrivateKey().Replace(text, "(private key hidden)");
		text = KeyShaped().Replace(text, "(hidden)");
		return NamedSecret().Replace(text, "${name}(hidden)");
	}

	public void Append(string folder, string prompt, string command, string output, string? message) {
		// Before StartAsync there's no current folder yet: nowhere to log.
		if (!Path.IsPathRooted(folder) || !Directory.Exists(folder)
			|| string.Equals(Environment.GetEnvironmentVariable(OffVariable), "off", StringComparison.OrdinalIgnoreCase)) {
			return;
		}

		var entry = new StringBuilder()
			.Append('[').Append(DateTime.Now.ToString(StampFormat, CultureInfo.InvariantCulture)).Append("] ")
			.Append(prompt).Append("> ").AppendLine(command);

		if (output.Length > 0) {
			entry.Append(output);

			if (!output.EndsWith('\n')) {
				entry.AppendLine();
			}
		}

		if (!string.IsNullOrWhiteSpace(message)) {
			entry.AppendLine(message);
		}

		entry.AppendLine();

		try {
			Limit(folder, DateTime.Now);
			File.AppendAllText(Path.Combine(folder, FileName), Scrub(entry.ToString()));
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
			// A folder we can't write to still runs commands; it just has no log.
			log.WriteLine($"Couldn't write {FileName} in {folder}: {exception.Message}");
		}
	}

	private static void Limit(string folder, DateTime now) {
		var path = Path.Combine(folder, FileName);
		var old = Path.Combine(folder, OldFileName);

		if (File.Exists(path) && new FileInfo(path).Length > MaxBytes) {
			File.Move(path, old, overwrite: true);
		}

		if (!int.TryParse(Environment.GetEnvironmentVariable(DaysVariable), out var days) || days < 1) {
			return;
		}

		var cutoff = now.AddDays(-days);

		if (File.Exists(old) && File.GetLastWriteTime(old) < cutoff) {
			File.Delete(old);
		}

		// Only the first entry is read unless there is something to drop.
		if (!File.Exists(path) || FirstStamp(path) is not { } first || first >= cutoff) {
			return;
		}

		var text = File.ReadAllText(path);
		var keep = EntryStart().Matches(text).FirstOrDefault(match => Stamp(match.Groups[1].Value) is { } stamp && stamp >= cutoff);
		var temporary = path + ".tmp";
		File.WriteAllText(temporary, keep is null ? "" : text[keep.Index..]);
		File.Move(temporary, path, overwrite: true);
	}

	private static DateTime? FirstStamp(string path) {
		using var reader = new StreamReader(path);
		return reader.ReadLine() is { } line && EntryStart().Match(line) is { Success: true } match ? Stamp(match.Groups[1].Value) : null;
	}

	private static DateTime? Stamp(string text) {
		return DateTime.TryParseExact(text, StampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var stamp) ? stamp : null;
	}
}
