using System.Text.Json;

using Alexander.Graphics;

namespace Alexander.Core;

// "settings.views" -> [{ViewId, Page}]: the gear page of every service view that declares one
// (IServiceViewProvider.ViewSettings), for the GUI's settings search.
internal sealed class ViewSettingsCallHandler(IEnumerable<IServiceViewProvider> providers) : ICallHandler {
	public string Name => "settings.views";

	public Task<string?> HandleAsync(string? payloadJson, CancellationToken cancellationToken) {
		return Task.FromResult<string?>(JsonSerializer.Serialize(providers.SelectMany(provider => provider.ViewSettings).ToList()));
	}
}
