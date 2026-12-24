using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Alexander.Services.PackageScan;

// One file of a panel package. Link: a linked (reparse point) folder or file, which is never followed.
public sealed record PackageFile(string Key, string Path, bool Link);

// What is in a package and its fingerprint. The GUI has a copy of the listing and the fingerprint
// (Alexander.Gui\Gui.PackageTrust.cs) - it can't reference this assembly; keep the two the same, or
// nothing that is approved here will load.
public static class PackageFiles {
	// Build settings MSBuild picks up from the folders above a project.
	private static readonly string[] AncestorFiles = [
		"Directory.Build.props", "Directory.Build.targets", "Directory.Build.rsp", "Directory.Packages.props", "nuget.config"
	];

	public static IReadOnlyList<PackageFile> List(string folder) {
		var root = new DirectoryInfo(System.IO.Path.GetFullPath(folder));
		var found = new List<PackageFile>();
		Walk(root, "", found);

		var depth = 1;

		for (var above = root.Parent; above is not null; above = above.Parent, depth++) {
			foreach (var name in AncestorFiles) {
				var path = System.IO.Path.Combine(above.FullName, name);

				if (File.Exists(path)) {
					found.Add(new PackageFile($"^{depth}/{name}", path, false));
				}
			}
		}

		return found.OrderBy(file => file.Key, StringComparer.Ordinal).ToList();
	}

	public static string Fingerprint(string folder) {
		var all = new StringBuilder();

		foreach (var file in List(folder)) {
			all.Append(file.Key).Append('\n');
			all.Append(file.Link ? "link" : Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file.Path)))).Append('\n');
		}

		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(all.ToString())));
	}

	// Build output: <package>\bin (the build stamps) and each part's bin and obj. A "bin" anywhere deeper is compiled
	// like any other folder, so it counts.
	private static bool IsOutput(string key) {
		var parts = key.Split('/');

		return parts[0].Equals("bin", StringComparison.OrdinalIgnoreCase)
			|| parts.Length == 2
				&& (parts[0].Equals("Commands", StringComparison.OrdinalIgnoreCase) || parts[0].Equals("Gui", StringComparison.OrdinalIgnoreCase))
				&& (parts[1].Equals("bin", StringComparison.OrdinalIgnoreCase) || parts[1].Equals("obj", StringComparison.OrdinalIgnoreCase));
	}

	private static void Walk(DirectoryInfo folder, string prefix, List<PackageFile> found) {
		foreach (var entry in folder.EnumerateFileSystemInfos()) {
			var key = prefix + entry.Name;
			var link = (entry.Attributes & FileAttributes.ReparsePoint) != 0 && entry.LinkTarget is not null;

			if (entry is DirectoryInfo directory) {
				if (IsOutput(key)) {
					continue;
				}

				if (link) {
					found.Add(new PackageFile(key, entry.FullName, true));
				} else {
					Walk(directory, key + "/", found);
				}
			} else {
				found.Add(new PackageFile(key, entry.FullName, link));
			}
		}
	}
}

public sealed record PackageApproval(string Folder, string Fingerprint, DateTimeOffset ApprovedAt, string Verdict, string Model);

// trust.json in the package registration folder: folders the owner trusts as they are (their own work), and
// packages approved after a scan, as they were when scanned.
public sealed class PackageTrustFile {
	public const string FileName = "trust.json";
	public const string RegistrationName = "installed.package";

	// Set by the GUI once it has listed the packages that were in use before there were scans.
	public bool Seeded { get; set; }
	public List<string> Trusted { get; set; } = [];
	public List<PackageApproval> Approved { get; set; } = [];

	private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

	public static string Normalize(string folder) {
		return System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(folder));
	}

	public static PackageTrustFile Load(string register) {
		var path = System.IO.Path.Combine(register, FileName);

		if (!File.Exists(path)) {
			return new PackageTrustFile();
		}

		return JsonSerializer.Deserialize<PackageTrustFile>(File.ReadAllText(path), Json)
			?? throw new InvalidOperationException($"{path} is empty. Delete it or restore it.");
	}

	public void Save(string register) {
		Directory.CreateDirectory(register);
		var path = System.IO.Path.Combine(register, FileName);
		var temporary = path + ".tmp";
		File.WriteAllText(temporary, JsonSerializer.Serialize(this, Json));
		File.Move(temporary, path, overwrite: true);
	}

	public bool IsTrusted(string folder) {
		return Trusted.Any(each => Normalize(each).Equals(Normalize(folder), StringComparison.OrdinalIgnoreCase));
	}

	public PackageApproval? ApprovalOf(string folder) {
		return Approved.FirstOrDefault(each => Normalize(each.Folder).Equals(Normalize(folder), StringComparison.OrdinalIgnoreCase));
	}

	public bool Forget(string folder) {
		var gone = Approved.RemoveAll(each => Normalize(each.Folder).Equals(Normalize(folder), StringComparison.OrdinalIgnoreCase));
		gone += Trusted.RemoveAll(each => Normalize(each).Equals(Normalize(folder), StringComparison.OrdinalIgnoreCase));
		return gone > 0;
	}
}
