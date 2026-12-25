using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Localization;

using ReviveSystem.Models;
using ReviveSystem.Utils;

namespace ReviveSystem.Services.ReviveProgress;

public sealed class ReviveProgressService(IStringLocalizer localizer, ReviveProgressDisplay display)
{
    private const string LogCategory = "ReviveProgress";

    private readonly PanoramaProgress _panorama = new();
    private bool _isPanoramaEnabled = display == ReviveProgressDisplay.Panorama;

    public void Show(CCSPlayerController player, string targetName, double fraction)
    {
        var title = string.Format(localizer["Reviving"], targetName);
        // NOTE: The key can stay held past the hold time when the player has no permission to revive
        var shownFraction = Math.Clamp(fraction, 0, 1);

        if (_isPanoramaEnabled && TryShowPanorama(player, title, shownFraction)) return;

        CenterHtmlProgress.Show(player, title, shownFraction);
    }

    public void CloseExpired() => _panorama.CloseExpired();

    public void Close(int slot) => _panorama.Close(slot);

    public void ForgetLayout() => _panorama.Forget();

    public void Remove() => _panorama.Remove();

    private bool TryShowPanorama(CCSPlayerController player, string title, double fraction)
    {
        try
        {
            _panorama.Show(player, title, fraction);
            return true;
        }
        catch (Exception exception)
        {
            _isPanoramaEnabled = false;
            _panorama.Remove();
            Logger.LogError(LogCategory, $"The Panorama panel failed, using CenterHtml until the plugin is reloaded: {exception}");
            return false;
        }
    }
}
