using System;
using System.IO;
using System.IO.Compression;
using Am.Core.Models;
using Am.Features.Archiving;

namespace Am.Infrastructure.Archiving;

public class ZipArchiver : IZipper
{
    private readonly AmConfig _config;

    public ZipArchiver(AmConfig config)
    {
        _config = config;
    }

    public void Zip()
    {
        Console.WriteLine("圧縮処理を開始します...");
        if (File.Exists(_config.ZipFilePath))
        {
            File.Delete(_config.ZipFilePath);
        }

        if (!Directory.Exists(_config.PublishOutputDir))
        {
            throw new DirectoryNotFoundException($"圧縮対象のディレクトリが見つかりません: {_config.PublishOutputDir}");
        }

        ZipFile.CreateFromDirectory(_config.PublishOutputDir, _config.ZipFilePath);
    }
}