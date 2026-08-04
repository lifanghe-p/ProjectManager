using System;
using System.IO;

namespace ProjectManager.Data;

/// <summary>数据库文件路径与连接串辅助</summary>
public static class DbPathHelper
{
    /// <summary>数据库文件位于用户 AppData\Local\ProjectManager\pm.db</summary>
    public static string GetDatabasePath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ProjectManager");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "pm.db");
    }

    public static string GetConnectionString()
        => $"Data Source={GetDatabasePath()}";

    /// <summary>日志目录</summary>
    public static string GetLogDirectory()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ProjectManager", "logs");
        Directory.CreateDirectory(folder);
        return folder;
    }
}
