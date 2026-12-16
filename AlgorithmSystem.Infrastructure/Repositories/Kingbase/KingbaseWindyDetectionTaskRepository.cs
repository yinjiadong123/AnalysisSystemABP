// Kingbase 直连版 Windy 测风雷达仓储
// 用于 FilePaths:DatabaseProvider = "Kingbase" 模式下的数据访问
// 与 EF Core 版的 WindyDetectionTaskRepository（MySQL）并存，业务层 IDetectionTaskRepository<T> 不变
//
// 设计说明：
//   EF Core 版  ：WindyDetectionTaskRepository : EfCoreRepository<WindyAnalysisSystemDbContext, ...>
//                 走 Pomelo + MySQL，依赖 DbContext
//   Kingbase 版 ：本类，不依赖 DbContext / EF Core，用 Dapper + Kdbndp_V9 直连 KingbaseES V009R001
//
// 表对照：
//   t_detect_overview, t_lidar_data（Navicat 拷贝 + 手工补外键 fk_lidar_data_overview）

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using Dapper;
using Kdbndp;
using Microsoft.Extensions.Logging;

namespace AlgorithmSystem.Infrastructure.Repositories.Kingbase
{
    /// <summary>
    /// 纯 Dapper 实现：不依赖 EF Core / DbContext / IRepository 抽象
    /// 仅实现窄接口 IDetectionTaskRepository&lt;WindyDetectionTask&gt; 的 6 个业务方法
    /// </summary>
    public class KingbaseWindyDetectionTaskRepository : IDetectionTaskRepository<WindyDetectionTask>
    {
        private readonly IKingbaseConnectionFactory _connectionFactory;
        private readonly ILogger<KingbaseWindyDetectionTaskRepository> _logger;

        public KingbaseWindyDetectionTaskRepository(
            IKingbaseConnectionFactory connectionFactory,
            ILogger<KingbaseWindyDetectionTaskRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        // ===== IDetectionTaskRepository<WindyDetectionTask> 6 个业务方法 =====

        public async Task<WindyDetectionTask> GetAsync(string id, bool includeProcessedDatas = false)
        {
            const string sql = @"
SELECT process_id, lidar_code, detect_mode, start_time, end_time,
       start_angle, end_angle, interval_angle, remark
FROM t_detect_overview
WHERE process_id = @id
LIMIT 1;";
            await using var conn = await _connectionFactory.OpenAsync();
            var row = await conn.QueryFirstOrDefaultAsync<OverviewRow>(sql, new { id });
            if (row is null) return null;
            var task = MapToTask(row);
            if (includeProcessedDatas) await LoadRawDatasAsync(conn, task, DateTime.MinValue, DateTime.MaxValue);
            return task;
        }

        public async Task<List<WindyDetectionTask>> GetListAsync(
            DateTime startTime, DateTime endTime, bool includeProcessedDatas = false)
        {
            const string sql = @"
SELECT process_id, lidar_code, detect_mode, start_time, end_time,
       start_angle, end_angle, interval_angle, remark
FROM t_detect_overview
WHERE (UPPER(COALESCE(detect_mode, '')) = 'DBS'
       AND start_time <= @endTime AND end_time >= @startTime)
   OR (UPPER(COALESCE(detect_mode, '')) <> 'DBS'
       AND start_time >= @startTime AND end_time <= @endTime)
ORDER BY start_time DESC;";
            await using var conn = await _connectionFactory.OpenAsync();
            var rows = await conn.QueryAsync<OverviewRow>(sql, new { startTime, endTime });
            var tasks = rows.Select(MapToTask).ToList();
            if (includeProcessedDatas)
            {
                foreach (var t in tasks)
                    await LoadRawDatasAsync(conn, t, DateTime.MinValue, DateTime.MaxValue);
            }
            return tasks;
        }

        public async Task<WindyDetectionTask> GetTaskByProcessIdAsync(
            string processId, DateTime start, DateTime end, bool includeDatas = false)
        {
            // 不带 includeDatas 走 overview 快速路径
            if (!includeDatas)
            {
                const string sql = @"
SELECT process_id, lidar_code, detect_mode, start_time, end_time,
       start_angle, end_angle, interval_angle, remark
FROM t_detect_overview
WHERE process_id = @processId
ORDER BY start_time DESC
LIMIT 1;";
                await using var conn = await _connectionFactory.OpenAsync();
                var row = await conn.QueryFirstOrDefaultAsync<OverviewRow>(sql, new { processId });
                return row is null ? null : MapToTask(row);
            }

            // includeDatas：一次读主 + 子，避开 MySQL 版本的"时间边界 0001-01-01 越界"问题
            await using var conn2 = await _connectionFactory.OpenAsync();
            var row2 = await conn2.QueryFirstOrDefaultAsync<OverviewRow>(@"
SELECT process_id, lidar_code, detect_mode, start_time, end_time,
       start_angle, end_angle, interval_angle, remark
FROM t_detect_overview
WHERE process_id = @processId
ORDER BY start_time DESC
LIMIT 1;", new { processId });
            if (row2 is null) return null;
            var task = MapToTask(row2);
            await LoadRawDatasAsync(conn2, task, start, end);
            return task;
        }

        public async Task<int> GetCountByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            const string sql = @"
SELECT COUNT(*) FROM t_detect_overview
WHERE start_time >= @startTime AND start_time <= @endTime;";
            await using var conn = await _connectionFactory.OpenAsync();
            return await conn.ExecuteScalarAsync<int>(sql, new { startTime, endTime });
        }

        public async Task<WindyDetectionTask> InsertAsync(
            WindyDetectionTask entity,
            bool autoSave = false,
            CancellationToken cancellationToken = default)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            if (string.IsNullOrWhiteSpace(entity.ProcessId))
                throw new ArgumentException("ProcessId 不能为空", nameof(entity));

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await using var tx = await conn.BeginTransactionAsync(cancellationToken);

            try
            {
                const string insertOverview = @"
INSERT INTO t_detect_overview
    (process_id, lidar_code, detect_mode, start_time, end_time,
     start_angle, end_angle, interval_angle, remark)
VALUES
    (@ProcessId, @LidarCode, @DetectMode, @StartTime, @EndTime,
     @StartAngle, @EndAngle, @StepAngle, @Remark)
ON CONFLICT (process_id) DO UPDATE
SET end_time = EXCLUDED.end_time
WHERE t_detect_overview.end_time IS NULL
   OR EXCLUDED.end_time > t_detect_overview.end_time;";
                var affected = await conn.ExecuteAsync(new CommandDefinition(
                    insertOverview,
                    new
                    {
                        entity.ProcessId,
                        entity.LidarCode,
                        entity.DetectMode,
                        entity.StartTime,
                        entity.EndTime,
                        entity.StartAngle,
                        entity.EndAngle,
                        StepAngle  = entity.StepAngle,    // 数据库列 interval_angle
                        entity.Remark
                    },
                    tx, cancellationToken: cancellationToken));

                if (entity.WindyRawDatas is { Count: > 0 })
                {
                    const string insertRaw = @"
INSERT INTO t_lidar_data
    (process_id, lidar_code, detect_time, data_path, source_type, data_type)
VALUES
    (@processId, @lidarCode, @detectTime, @dataPath, @sourceType, @dataType)
ON CONFLICT (process_id, detect_time, source_type, data_type) DO NOTHING;";
                    foreach (var d in entity.WindyRawDatas)
                    {
                        await conn.ExecuteAsync(new CommandDefinition(
                            insertRaw,
                            new
                            {
                                processId  = d.process_id,
                                lidarCode  = d.lidar_code,
                                detectTime = d.detect_time,
                                dataPath   = d.data_path,
                                sourceType = d.source_type,
                                dataType   = d.data_type
                            },
                            tx, cancellationToken: cancellationToken));
                    }
                }

                await tx.CommitAsync(cancellationToken);
                _logger.LogInformation(
                    "Kingbase Windy Insert 完成：processId={ProcessId}, 主表affected={Affected}, 子表={Children}",
                    entity.ProcessId, affected, entity.WindyRawDatas?.Count ?? 0);
                return entity;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }

        // ===== 帮助方法 =====

        /// <summary>
        /// 批量插入：同一事务内按批构造多行 VALUES 语句（每批最多 200 行），
        /// 把 N 次往返压缩为 2 条 INSERT，避免逐条写入的开销。
        /// </summary>
        public async Task InsertBatchAsync(
            IEnumerable<WindyDetectionTask> entities,
            CancellationToken cancellationToken = default)
        {
            var list = entities?
                .Where(e => e != null && !string.IsNullOrWhiteSpace(e.ProcessId))
                .ToList();
            if (list == null || list.Count == 0) return;

            // 同一批次内相同 ProcessId 合并
            var incoming = new Dictionary<string, WindyDetectionTask>();
            foreach (var entity in list)
            {
                if (incoming.TryGetValue(entity.ProcessId, out var current))
                {
                    foreach (var raw in entity.WindyRawDatas ?? Enumerable.Empty<WindyRawData>())
                        current.WindyRawDatas.Add(raw);
                    if (entity.EndTime > current.EndTime) current.EndTime = entity.EndTime;
                }
                else
                {
                    incoming[entity.ProcessId] = entity;
                }
            }

            var tasks = incoming.Values.ToList();
            const int batchSize = 200;

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await using var tx = await conn.BeginTransactionAsync(cancellationToken);

            try
            {
                for (int offset = 0; offset < tasks.Count; offset += batchSize)
                {
                    var overviewBatch = tasks.Skip(offset).Take(batchSize).ToList();

                    var (overviewSql, overviewArgs) = BuildOverviewInsert(overviewBatch);
                    await conn.ExecuteAsync(new CommandDefinition(
                        overviewSql, overviewArgs, tx, cancellationToken: cancellationToken));

                    var rawBatch = overviewBatch
                        .SelectMany(t => t.WindyRawDatas ?? new List<WindyRawData>())
                        .ToList();
                    if (rawBatch.Count > 0)
                    {
                        var (rawSql, rawArgs) = BuildRawInsert(rawBatch);
                        await conn.ExecuteAsync(new CommandDefinition(
                            rawSql, rawArgs, tx, cancellationToken: cancellationToken));
                    }
                }

                await tx.CommitAsync(cancellationToken);
                _logger.LogInformation(
                    "Kingbase Windy 批量 Insert 完成：任务 {TaskCount} 条", tasks.Count);
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }

        /// <summary>构造主表多行 INSERT（ON CONFLICT 幂等）。</summary>
        private static (string Sql, DynamicParameters Parameters) BuildOverviewInsert(
            IReadOnlyList<WindyDetectionTask> tasks)
        {
            var sql = new StringBuilder(
                "INSERT INTO t_detect_overview (process_id, lidar_code, detect_mode, start_time, end_time, " +
                "start_angle, end_angle, interval_angle, remark) VALUES ");
            var parameters = new DynamicParameters();

            for (int i = 0; i < tasks.Count; i++)
            {
                if (i > 0) sql.Append(',');
                sql.Append($"(@pid{i}, @lc{i}, @dm{i}, @st{i}, @et{i}, @sa{i}, @ea{i}, @ia{i}, @rm{i})");

                var task = tasks[i];
                parameters.Add($"pid{i}", task.ProcessId);
                parameters.Add($"lc{i}", task.LidarCode);
                parameters.Add($"dm{i}", task.DetectMode);
                parameters.Add($"st{i}", task.StartTime);
                parameters.Add($"et{i}", task.EndTime);
                parameters.Add($"sa{i}", task.StartAngle);
                parameters.Add($"ea{i}", task.EndAngle);
                parameters.Add($"ia{i}", task.StepAngle);
                parameters.Add($"rm{i}", task.Remark);
            }

            // 冲突时更新 end_time（仅当新值更晚或原值为 NULL），保持 end_time 单调递增
            sql.Append(@" ON CONFLICT (process_id) DO UPDATE
SET end_time = EXCLUDED.end_time
WHERE t_detect_overview.end_time IS NULL
   OR EXCLUDED.end_time > t_detect_overview.end_time;");
            return (sql.ToString(), parameters);
        }

        /// <summary>构造明细表多行 INSERT（ON CONFLICT 幂等）。</summary>
        private static (string Sql, DynamicParameters Parameters) BuildRawInsert(
            IReadOnlyList<WindyRawData> rawDatas)
        {
            var sql = new StringBuilder(
                "INSERT INTO t_lidar_data (process_id, lidar_code, detect_time, data_path, source_type, data_type) VALUES ");
            var parameters = new DynamicParameters();

            for (int i = 0; i < rawDatas.Count; i++)
            {
                if (i > 0) sql.Append(',');
                sql.Append($"(@rpid{i}, @rlc{i}, @rdt{i}, @rdp{i}, @rst{i}, @rdty{i})");

                var raw = rawDatas[i];
                parameters.Add($"rpid{i}", raw.process_id);
                parameters.Add($"rlc{i}", raw.lidar_code);
                parameters.Add($"rdt{i}", raw.detect_time);
                parameters.Add($"rdp{i}", raw.data_path);
                parameters.Add($"rst{i}", raw.source_type);
                parameters.Add($"rdty{i}", raw.data_type);
            }

            sql.Append(" ON CONFLICT (process_id, detect_time, source_type, data_type) DO NOTHING;");
            return (sql.ToString(), parameters);
        }

        private static async Task LoadRawDatasAsync(
            KdbndpConnection conn, WindyDetectionTask task, DateTime start, DateTime end)
        {
            // 避免 0001-01-01 越界问题（之前 MySQL 仓储踩的坑）
            var hasLower = start != DateTime.MinValue;
            var hasUpper = end   != DateTime.MaxValue;
            var sql = @"
SELECT process_id, lidar_code, detect_time, data_path, source_type, data_type
FROM t_lidar_data
WHERE process_id = @processId"
                + (hasLower ? " AND detect_time >= @start" : "")
                + (hasUpper ? " AND detect_time <= @end"   : "")
                + " ORDER BY detect_time ASC;";
            var rows = await conn.QueryAsync<RawRow>(sql, new
            {
                processId = task.ProcessId,
                start,
                end
            });
            task.WindyRawDatas = rows.Select(MapToRawData).ToList();
        }

        private static WindyDetectionTask MapToTask(OverviewRow r) => new(
            r.process_id,
            r.detect_mode,
            r.start_time,
            r.end_time,
            r.start_angle,
            r.end_angle,
            r.interval_angle)
        {
            LidarCode = r.lidar_code,
            Remark    = r.remark
        };

        private static WindyRawData MapToRawData(RawRow r) => new()
        {
            process_id  = r.process_id,
            lidar_code  = r.lidar_code,
            detect_time = r.detect_time,
            data_path   = r.data_path,
            source_type = r.source_type,
            data_type   = r.data_type
        };

        // Dapper 行模型
        private class OverviewRow
        {
            public string process_id { get; set; }
            public string? lidar_code { get; set; }
            public string detect_mode { get; set; }
            public DateTime start_time { get; set; }
            public DateTime end_time { get; set; }
            public float start_angle { get; set; }
            public float end_angle { get; set; }
            public float interval_angle { get; set; }
            public string? remark { get; set; }
        }

        private class RawRow
        {
            public string process_id { get; set; }
            public string? lidar_code { get; set; }
            public DateTime detect_time { get; set; }
            public string data_path { get; set; }
            public short source_type { get; set; }
            public int data_type { get; set; }
        }
    }
}
