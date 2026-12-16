// 探测 Kingbase.lidar.t_device_status 字段结构
using Dapper;
using Kdbndp;

const string KB = "Server=localhost;Port=54321;Database=lidar;User Id=root;Password=CHANGE_ME;Encoding=UTF-8;Timeout=10";
await using var conn = new KdbndpConnection(KB);
await conn.OpenAsync();

var cols = (await conn.QueryAsync<(string column_name, string data_type, string is_notnull)>(@"
SELECT a.attname, format_type(a.atttypid, a.atttypmod), a.attnotnull::text
FROM pg_attribute a
JOIN pg_class c ON a.attrelid = c.oid
JOIN pg_namespace n ON c.relnamespace = n.oid
WHERE n.nspname = 'public' AND c.relname = 't_device_status'
  AND a.attnum > 0 AND NOT a.attisdropped
ORDER BY a.attnum;")).ToList();
foreach (var (n, t, nn) in cols)
    Console.WriteLine($"  {n,-20} {t,-30} {(nn == "true" ? "NOT NULL" : "NULL")}");

var count = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM t_device_status;");
Console.WriteLine($"\nt_device_status 行数: {count}");

if (count > 0)
{
    var sample = await conn.QueryFirstOrDefaultAsync<dynamic>("SELECT * FROM t_device_status LIMIT 1;");
    if (sample is not null)
    {
        Console.WriteLine("\n样例行：");
        foreach (var item in (IDictionary<string, object>)sample)
            Console.WriteLine($"  {item.Key} = {item.Value}");
    }
}
