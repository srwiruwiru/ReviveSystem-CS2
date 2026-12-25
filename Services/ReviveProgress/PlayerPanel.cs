using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Extensions;

namespace ReviveSystem.Services.ReviveProgress;

// NOTE: The panel id must match revive_progress.xml
public readonly record struct PlayerPanel(CCSCustomHudLayout Layout, CCSPlayerController Player)
{
    private const string PanelId = "rvs-progress";

    public void SetVariable(string name, string value) => Layout.SetDialogVariableStringForPlayer(Player, PanelId, name, value);

    public void AddClass(string className) => Layout.SetHasClassForPlayer(Player, PanelId, className, true);

    public void RemoveClass(string className) => Layout.SetHasClassForPlayer(Player, PanelId, className, false);
}
