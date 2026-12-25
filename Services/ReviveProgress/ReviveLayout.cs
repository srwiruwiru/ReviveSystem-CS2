using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

namespace ReviveSystem.Services.ReviveProgress;

public sealed class ReviveLayout
{
    private const string DesignerName = "custom_hud_layout";
    private const string LayoutPath = "panorama/layout/custom_game/revivesystem/revive_progress.vxml_c";

    private uint? _handle;

    public CCSCustomHudLayout? Find()
    {
        if (_handle == null) return null;

        var layout = new CHandle<CCSCustomHudLayout>(_handle.Value).Value;
        return layout is { IsValid: true } ? layout : null;
    }

    public CCSCustomHudLayout Spawn()
    {
        var layout = Utilities.CreateEntityByName<CCSCustomHudLayout>(DesignerName);
        if (layout is not { IsValid: true }) throw new InvalidOperationException($"Could not create the {DesignerName} entity");

        layout.StrLayout = LayoutPath;
        layout.DispatchSpawn();
        _handle = layout.EntityHandle.Raw;
        return layout;
    }

    public void Forget() => _handle = null;

    public void Remove()
    {
        Find()?.Remove();
        Forget();
    }
}
