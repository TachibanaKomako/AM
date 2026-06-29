using System;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Am.Core.Models;
using Am.Features.Publishing;
using Am.Features.Archiving;
using Am.Features.Uploading;
using Am.Features.FileManagement;
using Am.Features.Configuration;
using Am.Features.Setup;
using Am.Infrastructure.Publishing;
using Am.Infrastructure.Archiving;
using Am.Infrastructure.Uploading;
using Am.Infrastructure.FileManagement;
using Am.Infrastructure.Setup;
using Am.Infrastructure.Configuration;
using Am.Orchestration;

namespace Am;

class Program
{
    // マジックストリングを定数として一元管理
    private const string ConfigFilePath = "./amconfig.json";
    
    private const string CommandVersionUp = "vu";
    private const string CommandInitialize = "i";
    private const string CommandCreateConfig = "c";

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine($"引数を指定してください: '{CommandVersionUp}' (バージョンアップ), '{CommandInitialize}' (初期化), '{CommandCreateConfig}' (設定ファイル生成)");
            return;
        }

        var command = args[0].ToLower();
        AmConfig config;

        // 設定ファイルが存在する場合は読み込み
        if (File.Exists(ConfigFilePath))
        {
            var jsonString = File.ReadAllText(ConfigFilePath);
            config = JsonSerializer.Deserialize<AmConfig>(jsonString) ?? new AmConfig();
        }
        else
        {
            // AmConfigが存在しないときは、設定ファイル生成コマンド以外は受け付けない
            if (command != CommandCreateConfig)
            {
                Console.WriteLine($"設定ファイルが見つかりません: {ConfigFilePath}");
                Console.WriteLine($"最初に '{CommandCreateConfig}' (設定ファイル生成) コマンドを実行してください。");
                return;
            }
            config = new AmConfig();
        }

        // DIコンテナのセットアップ
        var services = new ServiceCollection();

        // 共通設定 (Singleton)
        services.AddSingleton(config);

        // インフラストラクチャ層の登録 (Transient)
        services.AddTransient<IPublisher, PowerShellPublisher>();
        services.AddTransient<IZipper, ZipArchiver>();
        services.AddTransient<IUploader, FileUploader>();
        services.AddTransient<IFileDeleter, FileDeleter>();
        services.AddTransient<IIgnitionConfigUpdater, IgnitionConfigUpdater>();
        services.AddTransient<IInstallerCreator, InstallerCreator>();
        services.AddTransient<IBareCreator, BareCreator>();
        
        // 特殊な依存（プリミティブ型）を持つクラスはファクトリで登録
        services.AddTransient<IAmConfigCreator>(provider => new AmConfigCreator(ConfigFilePath));

        // ワークフロー（オーケストレーション層）の登録 (Transient)
        services.AddTransient<IVersionUpWorkflow, VersionUpWorkflow>();
        services.AddTransient<IInitializeWorkflow, InitializeWorkflow>();
        services.AddTransient<ICreateConfigWorkflow, CreateConfigWorkflow>();

        // サービスプロバイダーのビルド
        var serviceProvider = services.BuildServiceProvider();

        try
        {
            // switch文へ変更し、今後のコマンド拡張への耐性を向上
            switch (command)
            {
                case CommandVersionUp:
                    var versionUpWorkflow = serviceProvider.GetRequiredService<IVersionUpWorkflow>();
                    versionUpWorkflow.Execute();
                    Console.WriteLine("バージョンアップ処理が完了しました。");
                    break;

                case CommandInitialize:
                    var initWorkflow = serviceProvider.GetRequiredService<IInitializeWorkflow>();
                    initWorkflow.Execute();
                    Console.WriteLine("初期化処理が完了しました。");
                    break;

                case CommandCreateConfig:
                    var createConfigWorkflow = serviceProvider.GetRequiredService<ICreateConfigWorkflow>();
                    createConfigWorkflow.Execute();
                    Console.WriteLine("設定ファイル生成処理が完了しました。");
                    break;

                default:
                    Console.WriteLine($"不明なコマンドです: {command}");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"エラーが発生しました: {ex.Message}");
            Environment.Exit(1);
        }
    }
}