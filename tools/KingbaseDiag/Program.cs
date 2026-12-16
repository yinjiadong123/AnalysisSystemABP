// 最终验证
using Kdbndp;
using Dapper;

string connStr = "Server=localhost;Port=54321;Database=lidar;User Id=root;Password=CHANGE_ME;Encoding=UTF-8;Timeout=15";
await using var conn = new KdbndpConnection(connStr);
await conn.OpenAsync();

Console.WriteLine("=== 表列表 ===");
var tables = await conn.QueryAsync<string>(@"
    SELECT tablename FROM pg_tables WHERE schemaname = 'public' ORDER BY tablename");
foreach (var t in tables) Console.WriteLine("  " + t);

Console.WriteLine();
Console.WriteLine("=== 迁移记录 ===");
var migr = await conn.QueryAsync<(string ver, string desc, DateTime applied, int ms)>(@"
    SELECT version, description, applied_at, execution_ms
    FROM schema_migrations ORDER BY version");
foreach (var m in migr)
    Console.WriteLine($"  {m.ver} | {m.desc} | {m.applied} | {m.ms}ms");

Console.WriteLine();
Console.WriteLine("=== t_device_status 表结构 ===");
var cols = await conn.QueryAsync<(string col, string type, bool nullable)>(@"
    SELECT a.attname::text as col, format_type(a.atttypid, a.atttypmod) as type, NOT a.attnotnull as nullable
    FROM pg_attribute a
    JOIN pg_class c ON c.oid = a.attrelid
    LEFT JOIN pg_namespace n ON n.oid = c.relnamespace
    WHERE c.relname = 't_device_status' AND n.nspname = 'public'
      AND a.attnum > 0 AND NOT a.attisdropped
    ORDER BY a.attnum");
foreach (var c in cols)
    Console.WriteLine($"  {c.col}  {c.type}  nullable={c.nullable}");
