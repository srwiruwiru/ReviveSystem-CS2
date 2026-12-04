using System.Text.Json.Serialization;
using ReviveSystem.Utils;

namespace ReviveSystem.Configs;

public sealed class PermissionsConfig
{
    [JsonPropertyName("CanReviveOthersFlag")]
    [JsonConverter(typeof(StringListJsonConverter))]
    public List<string> CanReviveOthersFlag { get; set; } = ["@css/vip", "@css/vipplus"];

    [JsonPropertyName("CanBeRevivedFlag")]
    [JsonConverter(typeof(StringListJsonConverter))]
    public List<string> CanBeRevivedFlag { get; set; } = [];
}