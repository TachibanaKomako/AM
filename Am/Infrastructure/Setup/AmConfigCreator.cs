using System;
using System.IO;
using System.Text.Json;
using Am.Core.Models;
using Am.Features.Setup;

namespace Am.Infrastructure.Setup;

public class AmConfigCreator : IAmConfigCreator
{
    private readonly string _outputPath;

    public AmConfigCreator(string outputPath)
    {
        _outputPath = outputPath;
    }

    public void Create()
    {
        Console.WriteLine("AmConfigのbareファイルを作成します...");
        
        var options = new JsonSerializerOptions { WriteIndented = true };
        var jsonString = JsonSerializer.Serialize(new AmConfig(), options);
        
        File.WriteAllText(_outputPath, jsonString);
        Console.WriteLine($"{_outputPath} に設定ファイルの雛形を出力しました。");
    }
}