using System.Text.Json.Serialization;

namespace Ignition.Core.Models;

public class IgnitionConfig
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