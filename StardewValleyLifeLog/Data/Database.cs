using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Tables;

namespace StardewValleyLifeLog.Data;

/// <summary>
/// 数据库访问入口：负责 SQLite 连接创建、表结构初始化，并全局复用同一个连接。
/// </summary>
internal static class Database
{
    private const string DatabaseFileName = "life_log.db";

    private static readonly string[] InitializeSqlList = new[]
        {
            GameEventTable.CreateTableSql,
            NpcDialogueEventDetailTable.CreateTableSql,
        }
        .Concat(GameEventTable.CreateIndexSqls)
        .Concat(NpcDialogueEventDetailTable.CreateIndexSqls)
        .ToArray();

    private static readonly object SyncRoot = new();
    private static SqliteConnection? _connection;

    /// <summary>全局复用的数据库连接。数据库尚未初始化时抛出异常。</summary>
    public static SqliteConnection Connection =>
        _connection ?? throw new InvalidOperationException(
            "数据库尚未初始化，请先在游戏加载时调用 Database.Initialize。"
        );

    /// <summary>
    /// 初始化数据库连接并创建所有数据表。应在游戏加载时（GameLaunched）调用一次；
    /// 重复调用不会重复初始化。
    /// </summary>
    /// <param name="dataDirectory">SMAPI 的 Mod 目录（<see cref="IModHelper.DirectoryPath"/>）。</param>
    /// <param name="monitor">用于输出初始化日志。</param>
    /// <returns>初始化成功返回 <c>true</c>；失败返回 <c>false</c>。</returns>
    public static bool Initialize(string dataDirectory, IMonitor monitor)
    {
        lock (SyncRoot)
        {
            if (_connection is not null)
            {
                return true;
            }

            string dbPath = Path.Combine(dataDirectory, DatabaseFileName);
            SqliteConnection? connection = null;
            try
            {
                Directory.CreateDirectory(dataDirectory);
                connection = new SqliteConnection(
                    new SqliteConnectionStringBuilder { DataSource = dbPath }.ToString()
                );
                connection.Open();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    foreach (string sql in InitializeSqlList)
                    {
                        command.CommandText = sql;
                        command.ExecuteNonQuery();
                    }
                }

                _connection = connection;
                monitor.Log($"数据库初始化完成：{dbPath}", LogLevel.Info);
                return true;
            }
            catch (Exception ex)
            {
                connection?.Dispose();
                monitor.Log($"数据库初始化失败（{dbPath}）：{ex}", LogLevel.Error);
                return false;
            }
        }
    }

    /// <summary>在锁内使用全局连接执行数据库操作，避免多线程同时使用同一个 SQLite 连接。</summary>
    /// <typeparam name="T">操作返回的结果类型。</typeparam>
    /// <param name="action">使用全局连接执行的操作，其返回值作为本方法的返回值。</param>
    /// <returns><paramref name="action"/> 的返回值。</returns>
    /// <example>
    /// <code>
    /// int count = Database.Execute(connection =>
    /// {
    ///     using var command = connection.CreateCommand();
    ///     command.CommandText = "SELECT COUNT(*) FROM game_events";
    ///     return Convert.ToInt32(command.ExecuteScalar());
    /// });
    /// </code>
    /// </example>
    public static T Execute<T>(Func<SqliteConnection, T> action)
    {
        lock (SyncRoot)
        {
            return action(Connection);
        }
    }

    /// <summary>在锁内使用全局连接执行数据库操作（无返回值）。</summary>
    /// <param name="action">使用全局连接执行的操作。</param>
    /// <example>
    /// <code>
    /// Database.Execute(connection =>
    /// {
    ///     using var command = connection.CreateCommand();
    ///     command.CommandText =
    ///         "INSERT INTO game_events (event_type, event_time, created_at) VALUES ($type, $time, $createdAt)";
    ///     command.Parameters.AddWithValue("$type", "test");
    ///     command.Parameters.AddWithValue("$time", "2026-12-18T00:00:00");
    ///     command.Parameters.AddWithValue("$createdAt", "2026-12-18T00:00:00");
    ///     command.ExecuteNonQuery();
    /// });
    /// </code>
    /// </example>
    public static void Execute(Action<SqliteConnection> action)
    {
        lock (SyncRoot)
        {
            action(Connection);
        }
    }
}
