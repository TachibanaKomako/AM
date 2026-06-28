using System.Text.Json.Serialization;

namespace Am.Core.Models;

// Ignition側のConfig構造に合わせたモデル
public class IgnitionConfigData
{
    [JsonPropertyName("global_config_path")]
    public string GlobalConfigPath { get; set; } = string.Empty;

    [JsonPropertyName("versions_path")]
    public string VersionsPath { get; set; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("executable_name")]
    public string ExecutableName { get; set; } = string.Empty;
}