using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;

namespace ProjectManager.Data;

/// <summary>
/// 创建 DbContext 的简易工厂。
/// 首次创建时确保数据库与表结构已建立（EnsureCreated，进程内只执行一次）。
/// 后续模型演进请改用 EF 迁移。
/// </summary>
public static class DbContextFactory
{
    private static readonly object _lock = new();
    private static bool _initialized;

    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(DbPathHelper.GetConnectionString())
            .Options;

        var context = new AppDbContext(options);
        EnsureSchema(context);
        return context;
    }

    private static void EnsureSchema(AppDbContext context)
    {
        if (_initialized) return;
        lock (_lock)
        {
            if (_initialized) return;
            context.Database.EnsureCreated();
            _initialized = true;
        }
    }
}
