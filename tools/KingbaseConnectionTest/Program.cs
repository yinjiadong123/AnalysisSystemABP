// Kingbase 空库到生产就绪工具
// 1. 连接 postgres 系统库 → 创建 lidar 库（如不存在）
// 2. 连接 lidar 库 → 建业务表 + 补约束 + 验证
// 3. 验证 ON CONFLICT 链路

using Dapper;
using Kdbndp;

var host    = Environment.GetEnvironmentVariable("ANALYSIS_KINGBASE_HOST") ?? "localhost";
var port    = "54321";
var sysDb   = "system";     // Kingbase V9 默认系统库
var appDb   = "lidar";        // 业务库
var user    = "root";
var pwd     = Environment.GetEnvironmentVariable("ANALYSIS_KINGBASE_PASSWORD") ?? "";

string SysConn(string db) =>
    $"Server={host};Port={port};Database={db};User Id={user};Password={pwd};Encoding=UTF-8;Timeout=10;Command Timeout=30";

Console.WriteLine("==== Kingbase 空库到生产就绪工具 ====");
Console.WriteLine($"Host: {host}:{port}");
Console.WriteLine($"系统库: {sysDb}  |  业务库: {appDb}");
Console.WriteLine();



try
{
    // ==================== Step 1: 创建业务库 ====================
    Console.WriteLine("[Step 1] 创建业务库...");
    await using (var sysConn = new KdbndpConnection(SysConn(appDb))) // 先连目标库本身（幂等）
    {
        await sysConn.OpenAsync();
        // 检查目标库是否已存在
        var exists = await sysConn.ExecuteScalarAsync<bool>(
            "SELECT EXISTS(SELECT 1 FROM pg_database WHERE datname = @db);",
            new { db = appDb });
        if (exists)
        {
            Console.WriteLine($"  ✔ 库 '{appDb}' 已存在，跳过。");
        }
        else
        {
            // 在另一连接上建库（PG 要求从已有库触发 CREATE DATABASE）
            Console.WriteLine($"  → 库不存在，先建库 '{appDb}'...");
            // 找一个必定存在的库：尝试 template1（PG 标准模板库）
            await using (var tpl = new KdbndpConnection(
                $"Server={host};Port={port};Database=template1;User Id={user};Password={pwd};Encoding=UTF-8;Timeout=10;Command Timeout=30"))
            {
                await tpl.OpenAsync();
                await tpl.ExecuteAsync($"CREATE DATABASE \"{appDb}\";");
                Console.WriteLine($"  ✔ 库 '{appDb}' 在 template1 上创建完成。");
            }
        }
    }

    // ==================== Step 2: 建表 ====================
    Console.WriteLine();
    Console.WriteLine("[Step 2] 建表...");
    await using (var appConn = new KdbndpConnection(SysConn(appDb)))
    {
        await appConn.OpenAsync();

        // 2a. t_detect_overview
        await appConn.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS t_detect_overview (
    process_id     varchar(255)  NOT NULL,
    lidar_code     varchar(50)   NULL,
    detect_mode    varchar(50)   NULL,
    start_time     timestamp     NOT NULL,
    end_time       timestamp     NOT NULL,
    start_angle    real          NULL,
    end_angle      real          NULL,
    interval_angle real          NULL,
    remark         text          NULL,
    CONSTRAINT t_detect_overview_pkey PRIMARY KEY (process_id)
);");
        Console.WriteLine("  ✔ t_detect_overview");

        // 2b. t_lidar_data
        await appConn.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS t_lidar_data (
    process_id    varchar(255)  NOT NULL,
    lidar_code    varchar(50)   NULL,
    detect_time   timestamp     NOT NULL,
    data_path     text          NOT NULL,
    source_type   smallint      NOT NULL DEFAULT 0,
    data_type     integer       NOT NULL,
    CONSTRAINT pk_t_lidar_data PRIMARY KEY (process_id, detect_time, source_type, data_type)
);");
        Console.WriteLine("  ✔ t_lidar_data");

        // 2c. 索引
        await appConn.ExecuteAsync(@"
CREATE UNIQUE INDEX IF NOT EXISTS FK_time
    ON t_lidar_data (process_id, detect_time, source_type, data_type);
CREATE INDEX IF NOT EXISTS ix_overview_lidar_code
    ON t_detect_overview (lidar_code);
CREATE INDEX IF NOT EXISTS ix_overview_time
    ON t_detect_overview (start_time, end_time);
CREATE INDEX IF NOT EXISTS ix_lidar_data_process_id
    ON t_lidar_data (process_id);");
        Console.WriteLine("  ✔ 索引");

        // 2d. 外键
        await appConn.ExecuteAsync(@"
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'fk_lidar_data_overview'
    ) THEN
        ALTER TABLE t_lidar_data
        ADD CONSTRAINT fk_lidar_data_overview
        FOREIGN KEY (process_id) REFERENCES t_detect_overview(process_id)
        ON DELETE CASCADE;
    END IF;
END$$;");
        Console.WriteLine("  ✔ 外键");

        // ==================== Step 3: ON CONFLICT 验证 ====================
        Console.WriteLine();
        Console.WriteLine("[Step 3] ON CONFLICT 验证...");

        // 确保有一条主表
        var pid = await appConn.ExecuteScalarAsync<string>(
            "SELECT process_id FROM t_detect_overview LIMIT 1;");
        if (pid is null)
        {
            pid = "AUTO_TEST_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            await appConn.ExecuteAsync(@"
                INSERT INTO t_detect_overview (process_id, start_time, end_time, lidar_code, detect_mode)
                VALUES (@pid, @start, @end, 'TEST', 'ppi');",
                new { pid, start = DateTime.Now.AddMinutes(-5), end = DateTime.Now });
            Console.WriteLine($"  ✔ 创建测试主表: {pid}");
        }
        else
        {
            Console.WriteLine($"  ✔ 使用现有主表: {pid}");
        }

        var dt = DateTime.Now;
        var a1 = await appConn.ExecuteAsync(@"
            INSERT INTO t_lidar_data (process_id, lidar_code, detect_time, data_path, source_type, data_type)
            VALUES (@pid, 'TEST', @dt, '/path/test.bin', 0, 1)
            ON CONFLICT (process_id, detect_time, source_type, data_type) DO NOTHING;",
            new { pid, dt });
        var a2 = await appConn.ExecuteAsync(@"
            INSERT INTO t_lidar_data (process_id, lidar_code, detect_time, data_path, source_type, data_type)
            VALUES (@pid, 'TEST', @dt, '/path/test.bin', 0, 1)
            ON CONFLICT (process_id, detect_time, source_type, data_type) DO NOTHING;",
            new { pid, dt });
        var cnt = await appConn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM t_lidar_data WHERE process_id = @pid AND detect_time = @dt;",
            new { pid, dt });

        Console.WriteLine($"  首次 affected={a1}（期望=1）");
        Console.WriteLine($"  重复 affected={a2}（期望=0）");
        Console.WriteLine($"  确认行数={cnt}（期望=1）");

        if (a1 == 1 && a2 == 0 && cnt == 1)
        {
            Console.WriteLine("  🎉 ON CONFLICT 生效！");
        }
        else
        {
            Console.WriteLine("  ❌ ON CONFLICT 未生效！");
            Environment.ExitCode = 1; return;
        }

        // ==================== Step 4: 最终约束汇总 ====================
        Console.WriteLine();
        Console.WriteLine("[Step 4] 最终约束汇总...");
        var constraints = await appConn.QueryAsync<dynamic>(@"
            SELECT pk.conname, pk.contype,
                   CASE pk.contype WHEN 'p' THEN '主键'
                                   WHEN 'u' THEN '唯一索引'
                                   WHEN 'f' THEN '外键'
                                   ELSE pk.contype END AS kind,
                   pg_get_constraintdef(pk.oid) AS def,
                   c.relname AS tbl
            FROM pg_constraint pk
            JOIN pg_class c ON c.oid = pk.conrelid
            WHERE c.relname IN ('t_lidar_data', 't_detect_overview')
              AND pk.contype IN ('p','u','f')
            ORDER BY c.relname, pk.contype DESC;");
        foreach (var c in constraints)
            Console.WriteLine($"  [{c.kind}] {c.conname} on {c.tbl} → {c.def}");
    }

    Console.WriteLine();
    Console.WriteLine("🎉 全部完成。Kingbase 空库已就绪。");
    Console.WriteLine($"   连接串: Server={host};Port={port};Database={appDb};User Id={user};Password=CHANGE_ME");
}
catch (KdbndpException ex)
{
    Console.WriteLine($"\n❌ Kdbndp: {ex.Message} (ErrorCode={ex.ErrorCode})");
    if (ex.InnerException is not null) Console.WriteLine($"   Inner: {ex.InnerException.Message}");
    Environment.ExitCode = 1;
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ {ex.GetType().FullName}: {ex.Message}");
    Environment.ExitCode = 1;
}
