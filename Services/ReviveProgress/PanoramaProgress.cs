using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

namespace ReviveSystem.Services.ReviveProgress;

// NOTE: Every class and variable here must match revive_progress.xml and revive_progress.css
public sealed class PanoramaProgress
{
    private const string TitleVariable = "title";
    private const string PercentageVariable = "percentage";
    private const string OpenClass = "is-open";
    private const string FillClassPrefix = "rvs-fill-";
    private const int FillSteps = 20;
    // NOTE: A revive can stop in many ways (release, range, death), so a card that is not refreshed closes itself, like the center text
    private const float ExpirationSeconds = 0.25f;

    private readonly ReviveLayout _layout = new();
    private readonly Dictionary<int, ProgressCard> _cards = new();

    public void Show(CCSPlayerController player, string title, double fraction)
    {
        var panel = new PlayerPanel(_layout.Find() ?? SpawnLayout(), player);
        var card = FindOrOpenCard(panel);

        DrawTitle(panel, card, title);
        DrawPercentage(panel, card, (int)(fraction * 100));
        DrawFill(panel, card, (int)(fraction * FillSteps));
        card.ExpiresAt = Server.CurrentTime + ExpirationSeconds;
    }

    public void CloseExpired()
    {
        if (_cards.Count == 0) return;

        var currentTime = Server.CurrentTime;
        foreach (var (slot, card) in _cards)
        {
            if (currentTime >= card.ExpiresAt) Close(slot);
        }
    }

    public void Close(int slot)
    {
        if (!_cards.Remove(slot, out var card)) return;

        var layout = _layout.Find();
        var player = Utilities.GetPlayerFromSlot(slot);
        if (layout == null || player is not { IsValid: true }) return;

        var panel = new PlayerPanel(layout, player);
        panel.RemoveClass(OpenClass);
        if (card.FillStep.HasValue) panel.RemoveClass(FillClassPrefix + card.FillStep);
    }

    public void Forget()
    {
        _layout.Forget();
        _cards.Clear();
    }

    public void Remove()
    {
        _layout.Remove();
        _cards.Clear();
    }

    private CCSCustomHudLayout SpawnLayout()
    {
        // NOTE: A new entity starts empty, so what was sent to the previous one no longer counts
        _cards.Clear();
        return _layout.Spawn();
    }

    private ProgressCard FindOrOpenCard(PlayerPanel panel)
    {
        if (_cards.TryGetValue(panel.Player.Slot, out var card)) return card;

        card = new ProgressCard();
        _cards[panel.Player.Slot] = card;
        panel.AddClass(OpenClass);
        return card;
    }

    private static void DrawTitle(PlayerPanel panel, ProgressCard card, string title)
    {
        if (card.Title == title) return;

        panel.SetVariable(TitleVariable, title);
        card.Title = title;
    }

    private static void DrawPercentage(PlayerPanel panel, ProgressCard card, int percentage)
    {
        if (card.Percentage == percentage) return;

        panel.SetVariable(PercentageVariable, $"{percentage}%");
        card.Percentage = percentage;
    }

    private static void DrawFill(PlayerPanel panel, ProgressCard card, int fillStep)
    {
        if (card.FillStep == fillStep) return;

        if (card.FillStep.HasValue) panel.RemoveClass(FillClassPrefix + card.FillStep);
        panel.AddClass(FillClassPrefix + fillStep);
        card.FillStep = fillStep;
    }
}
