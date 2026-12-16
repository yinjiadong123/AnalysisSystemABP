// AnalysisSystem Migration 工具（Kingbase V009R001）
// 读取同目录下的 appsettings.json
// dotnet run

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Kdbndp;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

string kingbaseConnStr = config.GetConnectionString("Kingbase") ?? throw new InvalidOperationException("ConnectionStrings:Kingbase 未配置");
string sqlDir = Path.Combine(Directory.GetCurrentDirectory(), config["Migration:SqlDir"] ?? "Sql");

Console.WriteLine("=== AnalysisSystem Migration ===");
Console.WriteLine("Kingbase connection configured.");
Console.WriteLine("Scripts: " + sqlDir);
Console.WriteLine();

// 从连接串中解析各字段（EnsureDatabase 需要连接 template1）
string host = "", port = "54321", database = "", user = "", password = "";
foreach (var part in kingbaseConnStr.Split(';'))
{
    var kv = part.Split('=', 2);
    if (kv.Length < 2) continue;
    var key = kv[0].Trim();
    var val = kv[1].Trim();
    if (key.Equals("Server", StringComparison.OrdinalIgnoreCase)) host = val;
    if (key.Equals("Port", StringComparison.OrdinalIgnoreCase)) port = val;
    if (key.Equals("Database", StringComparison.OrdinalIgnoreCase)) database = val;
    if (key.Equals("User Id", StringComparison.OrdinalIgnoreCase) || key.Equals("User", StringComparison.OrdinalIgnoreCase)) user = val;
    if (key.Equals("Password", StringComparison.OrdinalIgnoreCase)) password = val;
}

// SHA256
string Sha256(string s)
{
    var bytes = Encoding.UTF8.GetBytes(s);
    var hash = SHA256.HashData(bytes);
    return Convert.ToHexString(hash).ToLowerInvariant();
}

// ScriptsHash
string ScriptsHash(string[] files)
{
    var sb = new StringBuilder();
    foreach (var f in files)
    {
        if (sb.Length > 0) sb.Append("|");
        sb.Append(Path.GetFileName(f));
        sb.Append(":");
        sb.Append(Sha256(File.ReadAllText(f)));
    }
    return Sha256(sb.ToString());
}

// EnsureDatabase — 连接 template1 库检查/创建业务库
async Task EnsureDatabase()
{
    var connStr = "Server=" + host + ";Port=" + port + ";Database=template1;User Id=" + user + ";Password=" + password + ";Encoding=UTF-8;Timeout=15";
    await using var conn = new KdbndpConnection(connStr);
    await conn.OpenAsync();
    var row = await conn.QueryFirstOrDefaultAsync<string>(
        "SELECT datname FROM pg_database WHERE datname=@db", new { db = database });
    if (row != null)
    {
        Console.WriteLine("DB '" + database + "' already exists.");
        return;
    }
    conn.Execute("CREATE DATABASE \"" + database + "\"");
    Console.WriteLine("DB '" + database + "' created.");
}

// EnsureMigrationsTable
async Task EnsureMigrationsTable()
{
    await using var conn = new KdbndpConnection(kingbaseConnStr);
    await conn.OpenAsync();
    conn.Execute(@"
        CREATE TABLE IF NOT EXISTS schema_migrations (
            version varchar(50) PRIMARY KEY,
            description text NOT NULL,
            applied_at timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
            execution_ms integer NOT NULL,
            checksum varchar(64) NOT NULL,
            scripts_hash varchar(64) NOT NULL,
            applied_by varchar(100) NOT NULL DEFAULT CURRENT_USER
        )");
    Console.WriteLine("schema_migrations table ready.");
}

// GetAppliedVersions
async Task<List<string>> GetAppliedVersions()
{
    await using var conn = new KdbndpConnection(kingbaseConnStr);
    await conn.OpenAsync();
    await EnsureMigrationsTable();
    var rows = await conn.QueryAsync<string>("SELECT version FROM schema_migrations ORDER BY version");
    return rows.ToList();
}

// ExecuteScriptFile — 整体执行（兼容 DO $$ PL/pgSQL 块）
async Task ExecuteScriptFile(string file)
{
    var sql = File.ReadAllText(file);
    await using var conn = new KdbndpConnection(kingbaseConnStr);
    await conn.OpenAsync();
    conn.Execute(sql);
}

// RecordMigration
async Task RecordMigration(string version, string file, string allHash)
{
    await using var conn = new KdbndpConnection(kingbaseConnStr);
    await conn.OpenAsync();
    await conn.ExecuteAsync(@"INSERT INTO schema_migrations (version,description,execution_ms,checksum,scripts_hash) VALUES (@v,@d,@ms,@c,@sh)",
        new { v = version, d = version, ms = 0, c = Sha256(File.ReadAllText(file)), sh = allHash });
}

// ---- MAIN ----
await EnsureDatabase();

var sqlFiles = Directory.GetFiles(sqlDir, "*.sql").OrderBy(f => Path.GetFileName(f)).ToArray();
Console.WriteLine("Scripts found: " + sqlFiles.Length);
foreach (var f in sqlFiles) Console.WriteLine("  " + Path.GetFileName(f));

var allHash = ScriptsHash(sqlFiles);
Console.WriteLine("Scripts hash: " + allHash);

var applied = await GetAppliedVersions();
var appliedCount = applied.Count;
var appliedStr = appliedCount == 0 ? "none" : string.Join(", ", applied);
Console.WriteLine("Already applied: " + appliedStr);

Console.WriteLine();
Console.WriteLine("Running migrations...");
foreach (var file in sqlFiles)
{
    var version = Path.GetFileNameWithoutExtension(file);
    if (applied.Contains(version))
    {
        Console.WriteLine("  SKIP " + version);
        continue;
    }
    var sw = Stopwatch.StartNew();
    try
    {
        await ExecuteScriptFile(file);
        sw.Stop();
        await RecordMigration(version, file, allHash);
        Console.WriteLine("  OK " + version + " (" + sw.ElapsedMilliseconds + "ms)");
    }
    catch (Exception ex)
    {
        sw.Stop();
        Console.WriteLine("  FAIL " + version + ": " + ex.Message);
        Environment.Exit(1);
        return;
    }
}

Console.WriteLine();
Console.WriteLine("=== Done. ===");
