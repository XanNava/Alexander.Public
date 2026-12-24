using Microsoft.Extensions.DependencyInjection;

using Alexander.Services.Contracts;

namespace Alexander.Services.PackageScan;

// Writes what the GUI reads: trust.json and, for a package installed from somewhere else, its registration.
public sealed class PackageRegister(string folder) {
	// The same place the GUI looks (PackageCatalog.RegisterFolder).
	public static string DefaultFolder {
		get {
			var overridden = Environment.GetEnvironmentVariable("ALEXANDER_PACKAGES");

			return PackageTrustFile.Normalize(!string.IsNullOrWhiteSpace(overridden)
				? overridden
				: Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Alexander", "packages"));
		}
	}

	public PackageTrustFile Load() => PackageTrustFile.Load(folder);

	public void Approve(string package, PackageApproval approval) {
		// Whatever it shipped already built goes, so what runs is built from what was scanned.
		foreach (var output in new[] { "bin", "Commands/bin", "Commands/obj", "Gui/bin", "Gui/obj" }) {
			var path = Path.Combine(package, output);

			if (Directory.Exists(path)) {
				Directory.Delete(path, recursive: true);
			}
		}

		var trust = Load();
		trust.Forget(package);
		trust.Approved.Add(approval);
		trust.Save(folder);
		Register(package);
	}

	public void Trust(string package) {
		var trust = Load();
		trust.Forget(package);
		trust.Trusted.Add(package);
		trust.Save(folder);
		Register(package);
	}

	public bool Remove(string package) {
		var trust = Load();

		if (!trust.Forget(package)) {
			return false;
		}

		trust.Save(folder);
		return true;
	}

	// A line in installed.package, unless the GUI finds the package already.
	private void Register(string package) {
		var parent = Path.GetDirectoryName(package)!;
		var registered = Directory.Exists(folder)
			? Directory.EnumerateFiles(folder, "*.package")
				.SelectMany(File.ReadAllLines)
				.Select(line => line.Trim().Trim('"'))
				.Where(line => line.Length > 0 && !line.StartsWith('#'))
				.Select(line => PackageTrustFile.Normalize(Path.GetFullPath(Environment.ExpandEnvironmentVariables(line), folder)))
				.ToList()
			: [];

		if (parent.Equals(folder, StringComparison.OrdinalIgnoreCase)
			|| registered.Contains(package, StringComparer.OrdinalIgnoreCase)
			|| registered.Contains(parent, StringComparer.OrdinalIgnoreCase)) {

			return;
		}

		Directory.CreateDirectory(folder);
		File.AppendAllText(Path.Combine(folder, PackageTrustFile.RegistrationName), package + Environment.NewLine);
	}
}

public static class PackageScanServiceCollectionExtensions {
	public static IServiceCollection AddAlexanderPackageScan(this IServiceCollection services) {
		services.AddSingleton(_ => new PackageRegister(PackageRegister.DefaultFolder));
		services.AddSingleton<PackageAiReview>();
		services.AddSingleton<IServiceCommandLayer, PackageCommandLayer>();
		return services;
	}
}
