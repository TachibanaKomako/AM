using System.Diagnostics;
using Ignition.Features.Update;

namespace Ignition.Infrastructure.Update;

public class ProcessAppLauncher : IAppLauncher
{
    public void Launch(string executableName)
    {
        var srcDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "src");
        var exePath = Path.Combine(srcDir, executableName);

        if (!File.Exists(exePath))
            throw new FileNotFoundException($"実行ファイルが見つかりません: {exePath}");

        var startInfo = new ProcessStartInfo
        {
            FileName = exePath,
            WorkingDirectory = srcDir,
            UseShellExecute = true
        };

        Process.Start(startInfo);
    }
}