using System;
using System.IO;
using System.Text.Json;
using Am.Core.Models;
using Am.Features.Setup;

namespace Am.Infrastructure.Setup;

public class AmConfigCreator : IAmConfigCreator
{
    private readonly AmConfig _config;

    public AmConfigCreator(AmConfig config)
    {
        _config = config;
    }

    public void Create()
    {
        Console.WriteLine("AmConfigのbareファイルを作成します...");
        
        var options = new JsonSerializerOptions { WriteIndented = true };
        var jsonString = JsonSerializer.Serialize(new AmConfig(), options);
        
        File.WriteAllText(_config.ConfigOutputPath, jsonString);
        Console.WriteLine($"{_config.ConfigOutputPath} に設定ファイルの雛形を出力しました。");
    }
}