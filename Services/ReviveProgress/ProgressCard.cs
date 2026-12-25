namespace ReviveSystem.Services.ReviveProgress;

public sealed class ProgressCard
{
    public string? Title { get; set; }
    public int? Percentage { get; set; }
    public int? FillStep { get; set; }
    public float ExpiresAt { get; set; }
}
