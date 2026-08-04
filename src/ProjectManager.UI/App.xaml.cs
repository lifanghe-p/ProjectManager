using System;
using System.IO;
using System.Windows;
using ProjectManager.Data;
using Serilog;

namespace ProjectManager.UI;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 初始化 Serilog 文件日志
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                Path.Combine(DbPathHelper.GetLogDirectory(), "pm-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7)
            .CreateLogger();

        // 确保数据库与表已创建（P0 阶段用 EnsureCreated，P1 起改用迁移）
        try
        {
            using var db = DbContextFactory.Create();
            db.Database.EnsureCreated();
            Log.Information("数据库已就绪：{Path}", DbPathHelper.GetDatabasePath());
        }
        catch (Exception ex)
        {
            Log.Error(ex, "初始化数据库失败");
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
