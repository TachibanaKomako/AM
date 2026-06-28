using Microsoft.Extensions.DependencyInjection;
using Ignition.Features.Update;
using Ignition.Infrastructure.Update;
using Ignition.Orchestration;

var services = new ServiceCollection();
services.AddTransient<IConfigProvider, JsonConfigProvider>();
services.AddTransient<IUpdateProcessor, ZipUpdateProcessor>();
services.AddTransient<IAppLauncher, ProcessAppLauncher>();
services.AddTransient<BootWorkflow>();
services.AddTransient<InitWorkflow>();

var provider = services.BuildServiceProvider();

try
{
    // 引数に --init または -i が指定されているか判定
    bool isInitMode = args.Length > 0 && (args[0] == "--init" || args[0] == "-i");

    if (isInitMode)
    {
        var initWorkflow = provider.GetRequiredService<InitWorkflow>();
        await initWorkflow.ExecuteAsync();
        
        Console.WriteLine("初期設定ファイル (ignition.ini) を作成しました。必要な設定を記述してください。");
        Console.WriteLine("Enterキーを押して終了してください...");
        Console.ReadLine();
    }
    else
    {
        var bootWorkflow = provider.GetRequiredService<BootWorkflow>();
        await bootWorkflow.ExecuteAsync();
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("処理中にエラーが発生し、停止しました。");
    Console.WriteLine(ex.Message);
    Console.ResetColor();
    Console.WriteLine("Enterキーを押して終了してください...");
    Console.ReadLine();
    Environment.Exit(1);
}