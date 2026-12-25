using System.Reflection;
using System.Runtime.InteropServices;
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
            HoeDiggingEventDetailTable.CreateTableSql,
            HoeDiggingEventDropTable.CreateTableSql,
            ItemPurchasedEventDetailTable.CreateTableSql,
            ItemSoldEventDetailTable.CreateTableSql,
            TrashCanSearchEventDetailTable.CreateTableSql,
            CropPlantingEventDetailTable.CreateTableSql,
            TreePlantingEventDetailTable.CreateTableSql,
            GrassPlantingEventDetailTable.CreateTableSql,
            CropHarvestEventDetailTable.CreateTableSql,
            FishCaughtEventDetailTable.CreateTableSql,
            FishCaughtEventTreasureTable.CreateTableSql,
            ForageCollectedEventDetailTable.CreateTableSql,
            TreeChoppedEventDetailTable.CreateTableSql,
            TreeChoppedEventDropTable.CreateTableSql,
            OreMinedEventDetailTable.CreateTableSql,
            OreMinedEventDropTable.CreateTableSql,
            MuseumDonationEventDetailTable.CreateTableSql,
            MuseumDonationEventRewardTable.CreateTableSql,
            QuestEventDetailTable.CreateTableSql,
            QuestEventRewardTable.CreateTableSql,
            ItemCraftedEventDetailTable.CreateTableSql,
            ItemCookedEventDetailTable.CreateTableSql,
            MonsterDefeatedEventDetailTable.CreateTableSql,
            MonsterDefeatedEventDropTable.CreateTableSql,
            PlayerFaintedEventDetailTable.CreateTableSql,
            PlayerFaintedEventLostItemTable.CreateTableSql,
            MilestoneEventDetailTable.CreateTableSql,
            MilestoneEventRewardTable.CreateTableSql,
            ArtisanGoodsHarvestEventDetailTable.CreateTableSql,
            AnimalPettedEventDetailTable.CreateTableSql,
            AnimalProduceCollectedEventDetailTable.CreateTableSql,
            SkillLevelUpEventDetailTable.CreateTableSql,
            BombExplosionEventDetailTable.CreateTableSql,
            BombExplosionEventDestroyedObjectTable.CreateTableSql,
            BombExplosionEventDropTable.CreateTableSql,
            NpcGiftEventDetailTable.CreateTableSql,
            NpcFriendshipChangedEventDetailTable.CreateTableSql,
        }
        .Concat(GameEventTable.CreateIndexSqls)
        .Concat(NpcDialogueEventDetailTable.CreateIndexSqls)
        .Concat(HoeDiggingEventDetailTable.CreateIndexSqls)
        .Concat(HoeDiggingEventDropTable.CreateIndexSqls)
        .Concat(ItemPurchasedEventDetailTable.CreateIndexSqls)
        .Concat(ItemSoldEventDetailTable.CreateIndexSqls)
        .Concat(TrashCanSearchEventDetailTable.CreateIndexSqls)
        .Concat(CropPlantingEventDetailTable.CreateIndexSqls)
        .Concat(TreePlantingEventDetailTable.CreateIndexSqls)
        .Concat(GrassPlantingEventDetailTable.CreateIndexSqls)
        .Concat(CropHarvestEventDetailTable.CreateIndexSqls)
        .Concat(FishCaughtEventDetailTable.CreateIndexSqls)
        .Concat(FishCaughtEventTreasureTable.CreateIndexSqls)
        .Concat(ForageCollectedEventDetailTable.CreateIndexSqls)
        .Concat(TreeChoppedEventDetailTable.CreateIndexSqls)
        .Concat(TreeChoppedEventDropTable.CreateIndexSqls)
        .Concat(OreMinedEventDetailTable.CreateIndexSqls)
        .Concat(OreMinedEventDropTable.CreateIndexSqls)
        .Concat(MuseumDonationEventDetailTable.CreateIndexSqls)
        .Concat(MuseumDonationEventRewardTable.CreateIndexSqls)
        .Concat(QuestEventDetailTable.CreateIndexSqls)
        .Concat(QuestEventRewardTable.CreateIndexSqls)
        .Concat(ItemCraftedEventDetailTable.CreateIndexSqls)
        .Concat(ItemCookedEventDetailTable.CreateIndexSqls)
        .Concat(MonsterDefeatedEventDetailTable.CreateIndexSqls)
        .Concat(MonsterDefeatedEventDropTable.CreateIndexSqls)
        .Concat(PlayerFaintedEventDetailTable.CreateIndexSqls)
        .Concat(PlayerFaintedEventLostItemTable.CreateIndexSqls)
        .Concat(MilestoneEventDetailTable.CreateIndexSqls)
        .Concat(MilestoneEventRewardTable.CreateIndexSqls)
        .Concat(ArtisanGoodsHarvestEventDetailTable.CreateIndexSqls)
        .Concat(AnimalPettedEventDetailTable.CreateIndexSqls)
        .Concat(AnimalProduceCollectedEventDetailTable.CreateIndexSqls)
        .Concat(SkillLevelUpEventDetailTable.CreateIndexSqls)
        .Concat(BombExplosionEventDetailTable.CreateIndexSqls)
        .Concat(BombExplosionEventDestroyedObjectTable.CreateIndexSqls)
        .Concat(BombExplosionEventDropTable.CreateIndexSqls)
        .Concat(NpcGiftEventDetailTable.CreateIndexSqls)
        .Concat(NpcFriendshipChangedEventDetailTable.CreateIndexSqls)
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
                RegisterSqliteNativeLibraryResolver(dataDirectory, monitor);
                connection = new SqliteConnection(
                    new SqliteConnectionStringBuilder { DataSource = dbPath }.ToString()
                );
                connection.Open();

                MigrateHoeDiggingEventDrops(connection, monitor);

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

    /// <summary>将旧版 hoe_digging_event_drops 表的 hoe_digging_event_detail_id 关联迁移为 game_event_id，并保留已有掉落记录。</summary>
    private static void MigrateHoeDiggingEventDrops(
        SqliteConnection connection,
        IMonitor monitor
    )
    {
        const string dropTableName = "hoe_digging_event_drops";
        HashSet<string> columns = GetTableColumns(connection, dropTableName);
        if (
            columns.Count == 0
            || !columns.Contains("hoe_digging_event_detail_id")
            || columns.Contains("game_event_id")
        )
        {
            return;
        }

        bool hasDetailTable =
            GetTableColumns(connection, "hoe_digging_event_details").Count > 0;
        using SqliteTransaction transaction = connection.BeginTransaction();
        try
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DROP TABLE IF EXISTS hoe_digging_event_drops_migrated;";
                command.ExecuteNonQuery();
            }

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"CREATE TABLE hoe_digging_event_drops_migrated (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    game_event_id INTEGER NOT NULL,
                    item_id TEXT NOT NULL,
                    item_name TEXT NOT NULL,
                    quantity INTEGER NOT NULL,
                    quality INTEGER NOT NULL
                );";
                command.ExecuteNonQuery();
            }

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = hasDetailTable
                    ? @"INSERT INTO hoe_digging_event_drops_migrated (
                        id, game_event_id, item_id, item_name, quantity, quality
                    )
                    SELECT
                        d.id,
                        COALESCE(detail.game_event_id, 0),
                        d.item_id,
                        d.item_name,
                        d.quantity,
                        d.quality
                    FROM hoe_digging_event_drops d
                    LEFT JOIN hoe_digging_event_details detail
                        ON detail.id = d.hoe_digging_event_detail_id;"
                    : @"INSERT INTO hoe_digging_event_drops_migrated (
                        id, game_event_id, item_id, item_name, quantity, quality
                    )
                    SELECT id, 0, item_id, item_name, quantity, quality
                    FROM hoe_digging_event_drops;";
                command.ExecuteNonQuery();
            }

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DROP TABLE hoe_digging_event_drops;";
                command.ExecuteNonQuery();
            }

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "ALTER TABLE hoe_digging_event_drops_migrated RENAME TO hoe_digging_event_drops;";
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            monitor.Log(
                "数据库迁移完成：hoe_digging_event_drops 已从 hoe_digging_event_detail_id 关联迁移为 game_event_id 关联。",
                LogLevel.Info
            );
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>读取指定表的列名集合；表不存在时返回空集合。</summary>
    private static HashSet<string> GetTableColumns(
        SqliteConnection connection,
        string tableName
    )
    {
        HashSet<string> columns = new(StringComparer.OrdinalIgnoreCase);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info({tableName});";
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            columns.Add(reader.GetString(1));
        }

        return columns;
    }

    /// <summary>为 SQLitePCLRaw 的 e_sqlite3 原生库注册当前平台的加载路径。</summary>
    private static void RegisterSqliteNativeLibraryResolver(string modDirectory, IMonitor monitor)
    {
        string? nativeLibraryPath = FindSqliteNativeLibraryPath(modDirectory);
        if (nativeLibraryPath is null)
        {
            monitor.Log(
                $"未找到当前平台的 SQLite 原生库（{RuntimeInformation.OSDescription} / {RuntimeInformation.ProcessArchitecture}），将使用默认方式加载 e_sqlite3。",
                LogLevel.Warn
            );
            return;
        }

        try
        {
            Assembly providerAssembly = typeof(SQLitePCL.SQLite3Provider_e_sqlite3).Assembly;
            NativeLibrary.SetDllImportResolver(
                providerAssembly,
                (libraryName, _, _) =>
                    string.Equals(libraryName, "e_sqlite3", StringComparison.OrdinalIgnoreCase)
                        ? NativeLibrary.Load(nativeLibraryPath)
                        : IntPtr.Zero
            );
        }
        catch (InvalidOperationException ex)
        {
            monitor.Log($"注册 SQLite 原生库解析器失败（{nativeLibraryPath}）：{ex}", LogLevel.Warn);
        }
    }

    /// <summary>获取 Mod 目录下与当前平台匹配的 e_sqlite3 原生库路径。</summary>
    private static string? FindSqliteNativeLibraryPath(string modDirectory)
    {
        string osDirectory;
        string nativeFileName;
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            osDirectory = "win";
            nativeFileName = "e_sqlite3.dll";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            osDirectory = "osx";
            nativeFileName = "libe_sqlite3.dylib";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            osDirectory = "linux";
            nativeFileName = "libe_sqlite3.so";
        }
        else
        {
            return null;
        }

        string? architecture = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X64 => "x64",
            Architecture.X86 => "x86",
            Architecture.Arm64 => "arm64",
            Architecture.Arm => "arm",
            _ => null,
        };
        if (architecture is null)
        {
            return null;
        }

        string[] runtimeIds =
            osDirectory == "linux"
                ? new[] { $"linux-{architecture}", $"linux-musl-{architecture}" }
                : new[] { $"{osDirectory}-{architecture}" };
        foreach (string runtimeId in runtimeIds)
        {
            string path = Path.Combine(modDirectory, "runtimes", runtimeId, "native", nativeFileName);
            if (File.Exists(path))
            {
                return path;
            }
        }

        return null;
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
