using System.Text.Json;
using AlgorithmSystem.Infrastructure.Repositories.Kingbase;
using Kdbndp;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public sealed class KingbaseOverlapFactAttribute : FactAttribute
{
    public KingbaseOverlapFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_PPI_DB_CONFIG")))
            Skip = "Opt-in Kingbase test: set WINDY_PPI_DB_CONFIG to the host configuration path.";
    }
}

public class KingbaseDbsOverlapTests
{
    [KingbaseOverlapFact]
    public async Task Dbs_intersection_is_inclusive_and_other_modes_keep_containment_rule()
    {
        var repository = CreateRepository();
        var tasks = await repository.GetListAsync(
            new DateTime(2026, 10, 1, 10, 0, 0), new DateTime(2026, 10, 1, 12, 0, 0));

        Assert.Equal(new[] { "dbs-boundary-end", "dbs-inner", "dbs-boundary-start", "dbs-right-overlap", "dbs-span", "dbs-left-overlap", "ppi-inner", "unknown-inner" }.Order(),
            tasks.Select(t => t.ProcessId).Order());
        Assert.DoesNotContain(tasks, t => t.ProcessId == "dbs-before" || t.ProcessId == "dbs-after" || t.ProcessId == "dbs-null-end");
        Assert.DoesNotContain(tasks, t => t.ProcessId == "ppi-span");
    }

    [KingbaseOverlapFact]
    public async Task Dbs_intersection_also_applies_when_including_raw_records()
    {
        var repository = CreateRepository();
        var tasks = await repository.GetListAsync(
            new DateTime(2026, 10, 1, 10, 0, 0), new DateTime(2026, 10, 1, 12, 0, 0), true);
        var task = Assert.Single(tasks, t => t.ProcessId == "dbs-span");
        Assert.Empty(task.WindyRawDatas);
    }

    private static KingbaseWindyDetectionTaskRepository CreateRepository()
    {
        using var config = JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("WINDY_PPI_DB_CONFIG")!));
        var builder = new KdbndpConnectionStringBuilder(config.RootElement.GetProperty("ConnectionStrings").GetProperty("Kingbase").GetString()!)
        {
            Pooling = false
        };
        return new KingbaseWindyDetectionTaskRepository(new TemporaryViewFactory(builder.ConnectionString),
            NullLogger<KingbaseWindyDetectionTaskRepository>.Instance);
    }

    /// <summary>真实金仓连接；仅创建本连接私有的临时视图，不修改任何业务表，关闭连接自动清理。</summary>
    private sealed class TemporaryViewFactory(string connectionString) : IKingbaseConnectionFactory
    {
        public async Task<KdbndpConnection> OpenAsync(CancellationToken cancellationToken = default)
        {
            var connection = new KdbndpConnection(connectionString);
            try
            {
                await connection.OpenAsync(cancellationToken);
                await using var command = connection.CreateCommand();
                command.CommandText = @"
CREATE TEMP VIEW t_detect_overview AS
SELECT v.process_id, 'test-radar'::text AS lidar_code, v.detect_mode, v.start_time, v.end_time,
       0::real AS start_angle, 0::real AS end_angle, 0::real AS interval_angle, NULL::text AS remark
FROM (VALUES
 ('dbs-span', 'DBS', TIMESTAMP '2026-10-01 09:00:00', TIMESTAMP '2026-10-01 13:00:00'),
 ('dbs-left-overlap', 'dbs', TIMESTAMP '2026-10-01 09:00:00', TIMESTAMP '2026-10-01 11:00:00'),
 ('dbs-right-overlap', 'DBS', TIMESTAMP '2026-10-01 11:00:00', TIMESTAMP '2026-10-01 13:00:00'),
 ('dbs-inner', 'DBS', TIMESTAMP '2026-10-01 10:30:00', TIMESTAMP '2026-10-01 11:30:00'),
 ('dbs-boundary-start', 'DBS', TIMESTAMP '2026-10-01 09:00:00', TIMESTAMP '2026-10-01 10:00:00'),
 ('dbs-boundary-end', 'DBS', TIMESTAMP '2026-10-01 12:00:00', TIMESTAMP '2026-10-01 13:00:00'),
 ('dbs-before', 'DBS', TIMESTAMP '2026-10-01 08:00:00', TIMESTAMP '2026-10-01 09:59:59'),
 ('dbs-after', 'DBS', TIMESTAMP '2026-10-01 12:00:01', TIMESTAMP '2026-10-01 13:00:00'),
 ('dbs-null-end', 'DBS', TIMESTAMP '2026-10-01 10:30:00', NULL::timestamp),
 ('ppi-inner', 'PPI', TIMESTAMP '2026-10-01 10:30:00', TIMESTAMP '2026-10-01 11:30:00'),
 ('ppi-span', 'PPI', TIMESTAMP '2026-10-01 09:00:00', TIMESTAMP '2026-10-01 13:00:00'),
 ('unknown-inner', 'OTHER', TIMESTAMP '2026-10-01 10:30:00', TIMESTAMP '2026-10-01 11:30:00')
) AS v(process_id, detect_mode, start_time, end_time);
CREATE TEMP VIEW t_lidar_data AS
SELECT NULL::text AS process_id, NULL::text AS lidar_code, NULL::timestamp AS detect_time,
       NULL::text AS data_path, NULL::smallint AS source_type, NULL::integer AS data_type WHERE FALSE;
SET default_transaction_read_only = on;";
                await command.ExecuteNonQueryAsync(cancellationToken);
                return connection;
            }
            catch { await connection.DisposeAsync(); throw; }
        }
    }
}
