using CounterStrikeSharp.API.Core;

namespace ReviveSystem.Services.ReviveProgress;

public static class CenterHtmlProgress
{
    private const int BarLength = 20;

    public static void Show(CCSPlayerController player, string title, double fraction)
    {
        var filledLength = (int)(BarLength * fraction);
        var progressBar = new string('▌', filledLength) + new string('░', BarLength - filledLength);
        var percentage = (int)(fraction * 100);

        player.PrintToCenterHtml($"{title} 『{progressBar}』 {percentage}%");
    }
}
