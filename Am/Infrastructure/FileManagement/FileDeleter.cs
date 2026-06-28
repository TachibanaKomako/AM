using System;
using System.IO;
using Am.Core.Models;
using Am.Features.FileManagement;

namespace Am.Infrastructure.FileManagement;

public class FileDeleter : IFileDeleter
{
    private readonly AmConfig _config;

    public FileDeleter(AmConfig config)
    {
        _config = config;
    }

    public void Delete()
    {
        Console.WriteLine("ローカルの圧縮ファイルを削除します...");
        if (File.Exists(_config.ZipFilePath))
        {
            File.Delete(_config.ZipFilePath);
        }
    }
}