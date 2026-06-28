using System;
using System.IO;
using Am.Core.Models;
using Am.Features.Uploading;

namespace Am.Infrastructure.Uploading;

public class FileUploader : IUploader
{
    private readonly AmConfig _config;

    public FileUploader(AmConfig config)
    {
        _config = config;
    }

    public void Upload()
    {
        Console.WriteLine("アップロード処理を開始します...");
        if (!Directory.Exists(_config.GlobalVersionsPath))
        {
            Directory.CreateDirectory(_config.GlobalVersionsPath);
        }

        var destinationPath = Path.Combine(_config.GlobalVersionsPath, $"{_config.TargetVersion}.zip");
        File.Copy(_config.ZipFilePath, destinationPath, overwrite: true);
    }
}