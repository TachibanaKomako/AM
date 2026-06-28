using System;
using System.IO;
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
        // ここにIgnition本体や初期ファイルのコピー処理などの要件が追加された場合は実装する
    }
}