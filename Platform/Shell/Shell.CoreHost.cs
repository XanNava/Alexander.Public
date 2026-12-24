using System.Reflection;
using System.Runtime.CompilerServices;

using Alexander.Contracts;

namespace Alexander.Shell;

internal sealed class CoreHost : IAsyncDisposable {
	private PluginLoadContext? context;
	private IDT? current;

	public IDT Current =>
		current ?? throw new InvalidOperationException("Core is not loaded.");

	// Null while Core hasn't been loaded (yet), or after disposal.
	public IDT? CurrentOrNull => current;

	// Set in host mode (HostSession): every Core generation loaded from
	// then on writes its output here - i.e. to the GUI - instead of the
	// console. Your existing build/rebuild code doesn't need to change.
	public IOutputSink? Output { get; set; }

	public async Task LoadAsync(
		string coreAssemblyPath,
		string launchFolder,
		string shellBaseDirectory,
		CancellationToken cancellationToken) {

		var nextContext = new PluginLoadContext(coreAssemblyPath);

		Assembly assembly;

		// From bytes (with the .pdb when present) so nothing in Core's bin
		// folder stays locked and /rebuild can overwrite it.
		using (var stream = new MemoryStream(await File.ReadAllBytesAsync(coreAssemblyPath, cancellationToken))) {
			var symbolsPath = Path.ChangeExtension(coreAssemblyPath, ".pdb");

			if (File.Exists(symbolsPath)) {
				using var symbols = new MemoryStream(await File.ReadAllBytesAsync(symbolsPath, cancellationToken));
				assembly = nextContext.LoadFromStream(stream, symbols);
			} else {
				assembly = nextContext.LoadFromStream(stream);
			}
		}

		var entryPointType = assembly.GetType("Alexander.Core.CoreEntryPoint")
			?? throw new InvalidOperationException(
				"Alexander.Core.CoreEntryPoint was not found in the " +
				"built Core assembly.");

		IDT instance;

		if (Output is { } output) {
			var createWithOutput = entryPointType.GetMethod(
				"CreateWithOutput",
				BindingFlags.Public | BindingFlags.Static,
				[typeof(string), typeof(string), typeof(IOutputSink)])
				?? throw new InvalidOperationException(
					DescribeMissingMethod(entryPointType, "CreateWithOutput", coreAssemblyPath));

			instance = (IDT)createWithOutput.Invoke(
				null,
				[launchFolder, shellBaseDirectory, output])!;
		} else {
			var createMethod = entryPointType.GetMethod(
				"Create",
				BindingFlags.Public | BindingFlags.Static,
				[typeof(string), typeof(string)])
				?? throw new InvalidOperationException(
					DescribeMissingMethod(entryPointType, "Create", coreAssemblyPath));

			instance = (IDT)createMethod.Invoke(
				null,
				[launchFolder, shellBaseDirectory])!;
		}

		context = nextContext;
		current = instance;

		cancellationToken.ThrowIfCancellationRequested();
	}

	public async Task SwapAsync(
		string coreAssemblyPath,
		string launchFolder,
		string shellBaseDirectory,
		CancellationToken cancellationToken) {

		var previous = (Context: context, Instance: current);

		await LoadAsync(
			coreAssemblyPath,
			launchFolder,
			shellBaseDirectory,
			cancellationToken);

		if (previous.Instance is not null) {
			await previous.Instance.DisposeAsync();
		}

		if (previous.Context is not null) {
			await UnloadContextAsync(previous.Context);
		}
	}

	public async ValueTask DisposeAsync() {
		if (current is not null) {
			await current.DisposeAsync();
			current = null;
		}

		if (context is not null) {
			await UnloadContextAsync(context);
			context = null;
		}
	}

	// Says WHY an entry point wasn't found: an old Core build without the
	// method, or a method whose parameter types come from a different copy
	// of a shared assembly (Contracts not shared by PluginLoadContext).
	private static string DescribeMissingMethod(Type entryPointType, string name, string coreAssemblyPath) {
		var candidates = entryPointType
			.GetMethods(BindingFlags.Public | BindingFlags.Static)
			.Where(method => method.Name == name)
			.ToList();

		if (candidates.Count == 0) {
			return $"CoreEntryPoint.{name} was not found in {coreAssemblyPath} " +
				$"(built {File.GetLastWriteTime(coreAssemblyPath):g}). " +
				"That Core build is out of date - rebuild Alexander.Core.";
		}

		var details = candidates
			.SelectMany(method => method.GetParameters())
			.Where(parameter => parameter.ParameterType.Assembly != typeof(object).Assembly)
			.Select(parameter => {
				var type = parameter.ParameterType;
				var context = System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(type.Assembly)?.Name ?? "?";
				return $"{type.FullName} from '{type.Assembly.GetName().Name}' (load context '{context}')";
			});

		return $"CoreEntryPoint.{name} exists but its parameter types don't match the Shell's: " +
			string.Join("; ", details) +
			$". The Shell uses '{typeof(IOutputSink).Assembly.GetName().Name}' from the default context - " +
			"PluginLoadContext must share that assembly with Core.";
	}

	// System.Text.Json remembers every type it has read or written, and a call given no options uses the framework's
	// own, which live as long as the program: one Core type serialized that way keeps every swapped-out Core loaded.
	// This clears what it remembers, the way the runtime does for hot reload (there is no public way to).
	private static void ForgetSerializedTypes() {
		typeof(System.Text.Json.JsonSerializer).Assembly
			.GetType("System.Text.Json.JsonSerializerOptionsUpdateHandler")?
			.GetMethod("ClearCache", BindingFlags.Public | BindingFlags.Static)?
			.Invoke(null, [null]);
	}

	// For Alexander.Panels.Test's memory check: what every Core swapped out so far had loaded, held weakly.
	private static readonly List<List<WeakReference>> retired = [];

	private static async Task UnloadContextAsync(PluginLoadContext context) {
		if (Environment.GetEnvironmentVariable("ALEXANDER_LEAK_CHECK") == "1") {
			ReportRetired();
			retired.Add(WeakAssemblies(context));
		}

		ForgetSerializedTypes();
		var weakReference = CreateWeakReference(context);

		for (var attempt = 0; weakReference.IsAlive && attempt < 10; attempt++) {
			GC.Collect();
			GC.WaitForPendingFinalizers();
			await Task.Delay(50);
		}
	}

	// The Cores swapped out BEFORE this one: by now nothing of the swap refers to them, so one still in memory is
	// held by something (a leak).
	private static void ReportRetired() {
		for (var attempt = 0; attempt < 6; attempt++) {
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}

		var held = retired.Count(core => core.Any(assembly => assembly.IsAlive));
		Console.Error.WriteLine($"LEAK-CHECK: {held} of {retired.Count} earlier Cores still held; {GC.GetTotalMemory(true) / 1048576} MB managed");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static List<WeakReference> WeakAssemblies(PluginLoadContext context) {
		return context.Assemblies.Select(assembly => new WeakReference(assembly)).ToList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static WeakReference CreateWeakReference(PluginLoadContext context) {
		context.Unload();

		return new WeakReference(context);
	}
}
