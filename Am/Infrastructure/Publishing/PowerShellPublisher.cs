using System;
using System.Diagnostics;
using Am.Core.Models;
using Am.Features.Publishing;

namespace Am.Infrastructure.Publishing;

public class PowerShellPublisher : IPublisher
{
    private readonly AmConfig _config;

    public PowerShellPublisher(AmConfig config)
    {
        _config = config;
    }

    public void Publish()
    {
        Console.WriteLine("発行処理を開始します...");
        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{_config.PublishCommand}\"",
            UseShellExecute = false
        };

        using var process = Process.Start(startInfo);
        process?.WaitForExit();

        if (process?.ExitCode != 0)
        {
            throw new Exception("発行コマンドの実行に失敗しました。");
        }
    }
}