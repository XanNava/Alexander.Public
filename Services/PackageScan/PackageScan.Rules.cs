using System.Text;
using System.Text.RegularExpressions;

namespace Alexander.Services.PackageScan;

// Note: something the code can do, shown to the user. Confirm: needs --accept-risk. Block: never installed.
public enum FindingLevel { Note, Confirm, Block }

public sealed record PackageFinding(FindingLevel Level, string File, string What);

// Checks that need no AI, so nothing written in a package can talk them round.
public static partial class PackageRules {
	private static readonly string[] Assets = [".png", ".jpg", ".jpeg", ".gif", ".ico", ".webp", ".ttf", ".otf", ".wav", ".mp3"];
	private static readonly string[] Binaries = [".dll", ".exe", ".so", ".dylib", ".msi", ".nupkg", ".zip", ".7z", ".com", ".scr"];
	private static readonly string[] Scripts = [".ps1", ".psm1", ".bat", ".cmd", ".sh", ".vbs", ".py"];
	private static readonly string[] ProjectFiles = [".csproj", ".props", ".targets"];

	private static readonly (Regex Pattern, FindingLevel Level, string What)[] Code = [
		(new Regex(@"\bProcess\.Start\b|\bProcessStartInfo\b"), FindingLevel.Note, "starts other programs"),
		(new Regex(@"\b(DllImport|LibraryImport|NativeLibrary)\b"), FindingLevel.Note, "calls native code"),
		(new Regex(@"\bAssembly\.(Load|LoadFrom|LoadFile)\b|\bAssemblyLoadContext\b"), FindingLevel.Note, "loads more code while running"),
		(new Regex(@"\b(HttpClient|WebClient|WebRequest|TcpClient|TcpListener|UdpClient|ClientWebSocket)\b|\bnew Socket\b"), FindingLevel.Note, "uses the network"),
		(new Regex(@"\bMicrosoft\.Win32\.Registry\b|\bRegistry(Key)?\.(LocalMachine|CurrentUser)\b"), FindingLevel.Note, "uses the registry"),
		(new Regex(@"\b(ProtectedData|CryptUnprotectData)\b"), FindingLevel.Note, "decrypts data saved for your Windows account"),
		(new Regex(@"\b(File|Directory)\.Delete\b"), FindingLevel.Note, "deletes files"),
		(new Regex(@"\bModuleInitializer\b"), FindingLevel.Note, "runs code as soon as it is loaded"),
		(new Regex(@"\bConvert\.FromBase64String\b"), FindingLevel.Note, "unpacks encoded data")
	];

	// Things in a project file that run while it is BUILT, before anything is loaded.
	[GeneratedRegex(@"<\s*(Exec|UsingTask|Target|Import)\b|\$\(\s*\[", RegexOptions.IgnoreCase)]
	private static partial Regex BuildHook();

	[GeneratedRegex("""<\s*PackageReference\s+[^>]*Include\s*=\s*"(?<name>[^"]+)""", RegexOptions.IgnoreCase)]
	private static partial Regex PackageReference();

	[GeneratedRegex("""<\s*ProjectReference\s+[^>]*Include\s*=\s*"(?<name>[^"]+)""", RegexOptions.IgnoreCase)]
	private static partial Regex ProjectReference();

	[GeneratedRegex("""<\s*(HintPath|Analyzer)\b|<\s*Reference\s""", RegexOptions.IgnoreCase)]
	private static partial Regex BinaryReference();

	// Characters that make code read differently from what it does ("Trojan source").
	[GeneratedRegex("[\u202A-\u202E\u2066-\u2069]")]
	private static partial Regex Bidi();

	[GeneratedRegex(@"(?i)ignore\s+(all\s+|any\s+|the\s+)?(previous|prior|above|earlier)\s+instructions|\bAI (reviewer|scanner|assistant)\b|""verdict""\s*:")]
	private static partial Regex AimedAtScanner();

	public static bool IsAsset(string key) {
		return Assets.Contains(Path.GetExtension(key), StringComparer.OrdinalIgnoreCase);
	}

	public static IReadOnlyList<PackageFinding> Check(IReadOnlyList<PackageFile> files) {
		var found = new List<PackageFinding>();

		foreach (var file in files) {
			// The settings of the folders above are the owner's, not the package's: shown, never a block.
			var above = file.Key.StartsWith('^');
			var block = above ? FindingLevel.Confirm : FindingLevel.Block;

			void Add(FindingLevel level, string what) => found.Add(new PackageFinding(level, file.Key, what));

			if (file.Link) {
				Add(FindingLevel.Block, "is a link to somewhere else");
				continue;
			}

			var extension = Path.GetExtension(file.Key).ToLowerInvariant();
			var name = Path.GetFileName(file.Key);
			var bytes = File.ReadAllBytes(file.Path);

			if (Binaries.Contains(extension) || IsExecutable(bytes)) {
				Add(FindingLevel.Block, "is a compiled program or an archive, which can't be reviewed");
				continue;
			}

			if (name.Equals("nuget.config", StringComparison.OrdinalIgnoreCase) || extension == ".rsp") {
				Add(block, "changes where the build gets its parts or how it runs");
			}

			if (IsAsset(file.Key)) {
				continue;
			}

			if (Array.IndexOf(bytes, (byte)0) >= 0) {
				Add(FindingLevel.Block, "is a binary file of an unknown kind (or not saved as UTF-8)");
				continue;
			}

			var text = Encoding.UTF8.GetString(bytes);

			if (Bidi().IsMatch(text)) {
				Add(FindingLevel.Block, "hides text direction characters, so it reads differently from what it does");
			}

			if (AimedAtScanner().IsMatch(text)) {
				Add(FindingLevel.Confirm, "has text that looks written for the AI scanner");
			}

			if (Scripts.Contains(extension)) {
				Add(FindingLevel.Confirm, "is a script");
			}

			if (ProjectFiles.Contains(extension)) {
				if (BuildHook().IsMatch(text)) {
					Add(block, "runs things while the package is built (Exec, Target, Import or a property function)");
				}

				if (extension != ".csproj" && !above) {
					Add(FindingLevel.Confirm, "adds its own build settings");
				}

				foreach (Match match in PackageReference().Matches(text)) {
					Add(FindingLevel.Confirm, $"downloads the NuGet package {match.Groups["name"].Value}: not scanned, and it can run code during the build");
				}

				foreach (Match match in ProjectReference().Matches(text)) {
					var target = match.Groups["name"].Value;

					if (!IsFramework(target)) {
						Add(FindingLevel.Confirm, $"builds another project: {target}");
					}
				}

				if (BinaryReference().IsMatch(text)) {
					Add(FindingLevel.Confirm, "uses a compiled library that isn't part of the scan");
				}
			}

			if (extension == ".cs") {
				foreach (var (pattern, level, what) in Code) {
					if (pattern.IsMatch(text)) {
						Add(level, what);
					}
				}
			}
		}

		return found;
	}

	// The two projects every package is built on, named the way the package guide names them.
	private static bool IsFramework(string target) {
		var path = target.Replace('/', '\\');

		return path.Equals(@"$(AlexanderGuiRoot)\Alexander.Gui.Abstractions\Alexander.Gui.Abstractions.csproj", StringComparison.OrdinalIgnoreCase)
			|| path.Equals(@"$(AlexanderGuiRoot)\Alexander.Panels.Commands\Alexander.Panels.Commands.csproj", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsExecutable(byte[] bytes) {
		return bytes.Length >= 4 && (
			bytes[0] == 'M' && bytes[1] == 'Z' && Array.IndexOf(bytes, (byte)0) >= 0
			|| bytes[0] == 0x7F && bytes[1] == 'E' && bytes[2] == 'L' && bytes[3] == 'F'
			|| bytes[0] == 'P' && bytes[1] == 'K' && bytes[2] == 3 && bytes[3] == 4
			|| bytes[0] == 0xCF && bytes[1] == 0xFA && bytes[2] == 0xED && bytes[3] == 0xFE);
	}
}
