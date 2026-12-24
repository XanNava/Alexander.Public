using Alexander.Contracts;
using Alexander.Services.Contracts;
using Alexander.Shared;

namespace Alexander.Services.PackageScan;

// "/package": scan, install and trust panel packages. The GUI builds and loads a package only when trust.json
// says it may (Alexander.Gui\Gui.PackageTrust.cs).
public sealed class PackageCommandLayer(
	PackageAiReview review,
	PackageRegister register,
	ICurrentFolder folders,
	IOutputWriter output) : IServiceCommandLayer {

	private static readonly CommandFlag PathFlag = new("--path", "The package's folder (the one holding Commands and Gui).");

	public string Name => "package";

	public string Description => "Panel packages: scanned for threats before they are installed.";

	public IReadOnlyList<CommandDefinition> Commands { get; } = [
		new CommandDefinition("install", "Scans a panel package (rules and your AI client, which is sent its source and costs money) and installs it if it passes.", [
			PathFlag,
			new("--accept-risk", "Install although the scan raised warnings. Never overrides a block or a malicious verdict.", IsBoolean: true)
		]),
		new CommandDefinition("scan", "Scans a panel package and installs nothing. Sends its source to your AI client.", [PathFlag]),
		new CommandDefinition("trust", "Lets a package of your own load and change without scans.", [
			PathFlag,
			new("--confirm", "Required: this package will run with your rights, unscanned.", IsBoolean: true)
		]),
		new CommandDefinition("list", "Lists trusted and installed packages.", []),
		new CommandDefinition("remove", "Stops a package loading (its files stay).", [PathFlag])
	];

	public async Task<DtResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken) {
		switch (command.Text.ToLowerInvariant()) {
			case "install":
				await InstallAsync(Folder(command), Has(command, "--accept-risk"), install: true, cancellationToken);
				break;
			case "scan":
				await InstallAsync(Folder(command), acceptRisk: false, install: false, cancellationToken);
				break;
			case "trust":
				Trust(Folder(command), Has(command, "--confirm"));
				break;
			case "list":
				List();
				break;
			case "remove":
				Remove(folders.Resolve(command.Required("--path")));
				break;
			default:
				throw new InvalidOperationException($"PackageCommandLayer cannot handle '{command.Text}'.");
		}

		return DtResult.Continue();
	}

	private static bool Has(ParsedCommand command, string flag) {
		return command.Flags.ContainsKey(flag);
	}

	private string Folder(ParsedCommand command) {
		var folder = PackageTrustFile.Normalize(folders.Resolve(command.Required("--path")));

		if (!new[] { "Commands", "Gui" }.Any(part => Directory.Exists(Path.Combine(folder, part)) && Directory.EnumerateFiles(Path.Combine(folder, part), "*.csproj").Any())) {
			throw new CommandValidationException($"{folder} isn't a panel package: it has no Commands or Gui project.");
		}

		return folder;
	}

	private async Task InstallAsync(string folder, bool acceptRisk, bool install, CancellationToken cancellationToken) {
		var files = PackageFiles.List(folder);
		var fingerprint = PackageFiles.Fingerprint(folder);
		var findings = PackageRules.Check(files);

		foreach (var group in findings.GroupBy(finding => (finding.Level, finding.What)).OrderByDescending(group => group.Key.Level)) {
			var label = group.Key.Level switch { FindingLevel.Block => "BLOCK", FindingLevel.Confirm => "WARN ", _ => "note " };
			output.WriteLine($"  {label} {group.Key.What}: {string.Join(", ", group.Select(finding => finding.File).Distinct().Take(4))}");
		}

		if (findings.Any(finding => finding.Level == FindingLevel.Block)) {
			output.WriteError("Not installed: blocked before the AI scan (nothing was sent). If this is your own work, use /package trust.");
			return;
		}

		output.WriteLine($"Sending the source of {files.Count(file => !PackageRules.IsAsset(file.Key))} file(s) to your default AI client...");
		var scan = await review.ReviewAsync(files, cancellationToken);

		foreach (var finding in scan.Findings) {
			output.WriteLine($"  AI   {finding}");
		}

		output.WriteLine($"AI verdict: {scan.Verdict.ToString().ToLowerInvariant()} ({scan.Model}){(scan.Why.Length > 0 ? " - " + scan.Why : "")}");

		if (!install) {
			return;
		}

		if (scan.Verdict is AiVerdict.Malicious or AiVerdict.Unknown) {
			output.WriteError("Not installed.");
			return;
		}

		if (!acceptRisk && (scan.Verdict == AiVerdict.Suspicious || findings.Any(finding => finding.Level == FindingLevel.Confirm))) {
			output.WriteError("Not installed: there are warnings. Read them, then add --accept-risk if you still want it (that scans again).");
			return;
		}

		if (PackageFiles.Fingerprint(folder) != fingerprint) {
			output.WriteError("Not installed: the files changed while they were being scanned.");
			return;
		}

		register.Approve(folder, new PackageApproval(folder, fingerprint, DateTimeOffset.Now, scan.Verdict.ToString().ToLowerInvariant(), scan.Model));
		output.WriteLine("Installed. It loads in the GUI now; any change to its files stops it until it is installed again.");
		output.WriteLine("A clean scan is not a guarantee: an AI can miss things.");
	}

	private void Trust(string folder, bool confirmed) {
		if (!confirmed) {
			output.WriteLine($"Trusting {folder} lets it run with your rights, unscanned, whatever it changes to. Add --confirm for your own work only.");
			return;
		}

		register.Trust(folder);
		output.WriteLine($"Trusted: {folder}");
	}

	private void List() {
		var trust = register.Load();

		foreach (var folder in trust.Trusted) {
			output.WriteLine($"  trusted    {folder}");
		}

		foreach (var approval in trust.Approved) {
			var same = Directory.Exists(approval.Folder) && PackageFiles.Fingerprint(approval.Folder) == approval.Fingerprint;
			output.WriteLine($"  {(same ? "installed " : "CHANGED   ")} {approval.Folder}  ({approval.Verdict}, {approval.ApprovedAt:yyyy-MM-dd}){(same ? "" : " - install it again")}");
		}

		if (trust.Trusted.Count + trust.Approved.Count == 0) {
			output.WriteLine("Nothing is listed yet. The GUI lists the packages you already had when it first starts with scanning.");
		}
	}

	private void Remove(string folder) {
		output.WriteLine(register.Remove(folder)
			? $"Removed: {folder} stops loading at the next GUI start."
			: $"Not listed: {folder}");
	}
}
