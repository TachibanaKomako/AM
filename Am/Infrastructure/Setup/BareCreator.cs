using System;
using System.IO;
using System.Text.Json;
using Am.Core.Models;
using Am.Features.Setup;

namespace Am.Infrastructure.Setup;

public class BareCreator : IBareCreator
{
    private readonly AmConfig _config;

    public BareCreator(AmConfig config)
    {
        _config = config;
    }

    public void CreateBare()
    {
        Console.WriteLine("bareディレクトリ(システム構成の雛形)を作成します...");
        if (Directory.Exists(_config.BareOutputPath))
        {
            Directory.Delete(_config.BareOutputPath, true);
        }
        
        Directory.CreateDirectory(_config.BareOutputPath);

        // 1. Ignition.exe のコピー
        // 実行ファイルと同じ階層、またはカレントディレクトリにある想定
        var sourceIgnitionExePath = AmConfig.IgnitionExeName;
        if (File.Exists(sourceIgnitionExePath))
        {
            File.Copy(sourceIgnitionExePath, _config.BareOutputIgnitionExePath, true);
            Console.WriteLine($"{AmConfig.IgnitionExeName} をコピーしました。");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"警告: コピー元の {AmConfig.IgnitionExeName} が見つかりません。({sourceIgnitionExePath})");
            Console.ResetColor();
        }

        // 2. アイコンファイルのコピー
        if (File.Exists(_config.IconFilePath))
        {
            File.Copy(_config.IconFilePath, _config.BareOutputIconPath, true);
            Console.WriteLine($"{AmConfig.IconFileName} をコピーしました。");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"警告: コピー元のアイコンが見つかりません。({_config.IconFilePath})");
            Console.ResetColor();
        }

        // 3. IgnitionConfig (version 0.0.0) の作成
        var initialConfig = new IgnitionConfigData
        {
            GlobalConfigPath = _config.GlobalConfigPath,
            VersionsPath = _config.GlobalVersionsPath,
            Version = "0.0.0", // 初回起動時に必ず更新が走るように 0.0.0 で固定
            ExecutableName = _config.ExecutableName
        };

        var options = new JsonSerializerOptions { WriteIndented = true };
        var jsonString = JsonSerializer.Serialize(initialConfig, options);
        File.WriteAllText(_config.BareOutputIgnitionConfigPath, jsonString);
        Console.WriteLine($"初期設定ファイルを作成しました。({_config.BareOutputIgnitionConfigPath})");
    }
}