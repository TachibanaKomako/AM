using System;
using System.IO;
using System.Text.Json;
using Am.Core.Models;
using Am.Features.Configuration;

namespace Am.Infrastructure.Configuration;

public class IgnitionConfigUpdater : IIgnitionConfigUpdater
{
    private readonly AmConfig _config;

    public IgnitionConfigUpdater(AmConfig config)
    {
        _config = config;
    }

    public void Update()
    {
        Console.WriteLine("IgnitionConfigをアップデートします...");

        var globalDir = Path.GetDirectoryName(_config.GlobalConfigPath);
        if (!string.IsNullOrEmpty(globalDir) && !Directory.Exists(globalDir))
        {
            Directory.CreateDirectory(globalDir);
        }

        IgnitionConfigData ignitionConfig;

        if (File.Exists(_config.GlobalConfigPath))
        {
            var jsonString = File.ReadAllText(_config.GlobalConfigPath);
            ignitionConfig = JsonSerializer.Deserialize<IgnitionConfigData>(jsonString) ?? new IgnitionConfigData();
        }
        else
        {
            ignitionConfig = new IgnitionConfigData
            {
                GlobalConfigPath = _config.GlobalConfigPath,
                VersionsPath = _config.GlobalVersionsPath,
                ExecutableName = _config.ExecutableName
            };
        }

        ignitionConfig.Version = _config.TargetVersion;
        ignitionConfig.ExecutableName = _config.ExecutableName; // 既存ファイルがある場合も上書き更新する

        var options = new JsonSerializerOptions { WriteIndented = true };
        var newJsonString = JsonSerializer.Serialize(ignitionConfig, options);
        
        File.WriteAllText(_config.GlobalConfigPath, newJsonString);
    }
}