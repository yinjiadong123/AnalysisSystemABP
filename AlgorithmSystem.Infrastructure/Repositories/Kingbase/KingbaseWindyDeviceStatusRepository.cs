// Kingbase 直连版 Windy 测风雷达设备状态仓储
// 与 EF Core 版 WindyDeviceStatusRepository（MySQL）并存

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AlgorithmSystem.Infrastructure.Repositories.Kingbase
{
    /// <summary>
    /// 纯 Dapper 实现：不依赖 EF Core / DbContext / IRepository 抽象
    /// 仅实现窄接口 IDetectionTaskRepository&lt;WindyDeviceStatus&gt; 的 6 个业务方法
    /// </summary>
    public class KingbaseWindyDeviceStatusRepository : IDetectionTaskRepository<WindyDeviceStatus>
    {
        private readonly IKingbaseConnectionFactory _connectionFactory;
        private readonly ILogger<KingbaseWindyDeviceStatusRepository> _logger;

        public KingbaseWindyDeviceStatusRepository(
            IKingbaseConnectionFactory connectionFactory,
            ILogger<KingbaseWindyDeviceStatusRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        // ===== IDetectionTaskRepository<T>（6 个业务方法） =====

        public async Task<WindyDeviceStatus> GetAsync(string id, bool includeProcessedDatas = false)
        {
            const string sql = @"
SELECT ""fileName"" AS FileName, ""statusInfo"" AS StatusInfo,
       ""createTime"" AS CreateTime, ""lidarCode"" AS LidarCode
FROM t_device_status
WHERE ""fileName"" = @id
LIMIT 1;";
            await using var conn = await _connectionFactory.OpenAsync();
            return await conn.QueryFirstOrDefaultAsync<WindyDeviceStatus>(sql, new { id });
        }

        public async Task<List<WindyDeviceStatus>> GetListAsync(
            DateTime startTime, DateTime endTime, bool includeProcessedDatas = false)
        {
            const string sql = @"
SELECT ""fileName"" AS FileName, ""statusInfo"" AS StatusInfo,
       ""createTime"" AS CreateTime, ""lidarCode"" AS LidarCode
FROM t_device_status
WHERE ""createTime"" >= @startTime AND ""createTime"" <= @endTime
ORDER BY ""createTime"" DESC;";
            await using var conn = await _connectionFactory.OpenAsync();
            return (await conn.QueryAsync<WindyDeviceStatus>(sql, new { startTime, endTime })).ToList();
        }

        public async Task<int> GetCountByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            const string sql = @"
SELECT COUNT(*) FROM t_device_status
WHERE ""createTime"" >= @startTime AND ""createTime"" <= @endTime;";
            await using var conn = await _connectionFactory.OpenAsync();
            return await conn.ExecuteScalarAsync<int>(sql, new { startTime, endTime });
        }

        public async Task<WindyDeviceStatus> GetTaskByProcessIdAsync(
            string processId, DateTime start, DateTime end, bool includeDatas = false)
        {
            // device status 没有"processId"概念，fileName 即主键
            return await GetAsync(processId);
        }

        public async Task<WindyDeviceStatus> InsertAsync(
            WindyDeviceStatus entity, bool autoSave, CancellationToken cancellationToken)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            const string sql = @"
INSERT INTO t_device_status (""fileName"", ""statusInfo"", ""createTime"", ""lidarCode"")
VALUES (@FileName, @StatusInfo, @CreateTime, @LidarCode)
ON CONFLICT (""fileName"") DO UPDATE SET
    ""statusInfo"" = EXCLUDED.""statusInfo"",
    ""createTime"" = EXCLUDED.""createTime"",
    ""lidarCode""  = EXCLUDED.""lidarCode"";";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await conn.ExecuteAsync(new CommandDefinition(sql, entity, cancellationToken: cancellationToken));
            return entity;
        }

        public async Task<WindyDeviceStatus> UpdateAsync(
            WindyDeviceStatus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            const string sql = @"
UPDATE t_device_status SET
    ""statusInfo"" = @StatusInfo,
    ""createTime"" = @CreateTime,
    ""lidarCode""  = @LidarCode
WHERE ""fileName"" = @Id;";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await conn.ExecuteAsync(new CommandDefinition(sql, new
            {
                entity.Id,
                entity.StatusInfo,
                entity.CreateTime,
                entity.LidarCode
            }, cancellationToken: cancellationToken));
            return entity;
        }

        public async Task DeleteAsync(
            WindyDeviceStatus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await DeleteAsync(entity.Id, autoSave, cancellationToken);
        }

        public async Task DeleteAsync(
            string id, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            const string sql = @"DELETE FROM t_device_status WHERE ""fileName"" = @id;";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await conn.ExecuteAsync(new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
        }

        public async Task<List<WindyDeviceStatus>> GetListAsync(
            bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            const string sql = @"
SELECT ""fileName"" AS FileName, ""statusInfo"" AS StatusInfo,
       ""createTime"" AS CreateTime, ""lidarCode"" AS LidarCode
FROM t_device_status
ORDER BY ""createTime"" DESC;";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            return (await conn.QueryAsync<WindyDeviceStatus>(sql)).ToList();
        }

        public async Task<List<WindyDeviceStatus>> GetListAsync(
            string sorting, int maxResultCount, int skipCount,
            bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            var safeSorting = string.IsNullOrWhiteSpace(sorting) ? "\"createTime\" DESC" : sorting;
            var sql = $@"
SELECT ""fileName"" AS FileName, ""statusInfo"" AS StatusInfo,
       ""createTime"" AS CreateTime, ""lidarCode"" AS LidarCode
FROM t_device_status
ORDER BY {safeSorting}
LIMIT @limit OFFSET @offset;";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            return (await conn.QueryAsync<WindyDeviceStatus>(
                new CommandDefinition(sql, new { limit = maxResultCount, offset = skipCount }, cancellationToken: cancellationToken))).ToList();
        }

        public async Task<long> GetCountAsync(CancellationToken cancellationToken = default)
        {
            const string sql = "SELECT COUNT(*) FROM t_device_status;";
            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            return await conn.ExecuteScalarAsync<long>(sql);
        }
    }
}
