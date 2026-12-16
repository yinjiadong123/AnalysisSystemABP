using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Kdbndp;
using Microsoft.Extensions.Logging;

namespace AlgorithmSystem.Infrastructure.Repositories.Kingbase
{
    /// <summary>
    /// 人大金仓直连仓储（Dapper 版）：基于 Kdbndp_V9 ADO.NET 驱动 + Dapper 半 ORM 访问 KingbaseES V009R001。
    /// 表名：<c>kb_t_demo_task</c>（与原 MySQL <c>t_detection_task</c> 解耦）。
    /// </summary>
    public class KingbaseDetectionTaskRepository
    {
        private readonly IKingbaseConnectionFactory _connectionFactory;
        private readonly ILogger<KingbaseDetectionTaskRepository> _logger;

        public KingbaseDetectionTaskRepository(
            IKingbaseConnectionFactory connectionFactory,
            ILogger<KingbaseDetectionTaskRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        /// <summary>
        /// 端到端测试脚本：按 Kingbase 9.0 PG 兼容模式建 <c>t_lidar_data</c>，
        /// 并补齐 EF Core 期望的外键 + 复合主键 + 唯一索引。
        ///
        /// 来源对照：
        ///   MySQL  原版  ：t_lidar_data  （process_id, detect_time, source_type, data_type 复合主键）
        ///   Kingbase 转换：t_lidar_data  （同上，并显式加 FK → t_detect_overview.process_id）
        /// </summary>
        public async Task EnsureT_lidar_dataTableAsync(CancellationToken cancellationToken = default)
        {
            // 单条 DDL 失败时 Kingbase 会回滚整段事务，但 SQL 用 IF NOT EXISTS 包了，
            // 重跑也安全。
            const string sql = @"
CREATE TABLE IF NOT EXISTS t_lidar_data (
    lidar_code    varchar(50),
    process_id    varchar(255)  NOT NULL,
    detect_time   timestamp     NOT NULL,
    data_path     varchar(500)  NOT NULL,
    source_type   smallint      NOT NULL,
    data_type     integer       NOT NULL,
    PRIMARY KEY (process_id, detect_time, source_type, data_type),
    CONSTRAINT fk_lidar_data_overview
        FOREIGN KEY (process_id) REFERENCES t_detect_overview(process_id)
        ON DELETE CASCADE
);";

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await using var cmd = new KdbndpCommand(sql, conn);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            // 显式加索引（Kingbase PK 自带索引，FK 列另加一个走 JOIN）
            const string idxSql = @"
CREATE INDEX IF NOT EXISTS ix_lidar_data_process_id
    ON t_lidar_data (process_id);";
            await using var idxCmd = new KdbndpCommand(idxSql, conn);
            await idxCmd.ExecuteNonQueryAsync(cancellationToken);

            _logger.LogInformation("Kingbase t_lidar_data 已就绪（含 FK + 复合主键 + process_id 索引）。");
        }

        /// <summary>
        /// 把 src 数据按 Kingbase PG 兼容模式重新 insert。
        /// 字段值在传入前必须已"清洗"为 PG 兼容风格：
        ///   - tinyint(1)  → bool
        ///   - datetime    → timestamp
        ///   - 字符集      → UTF-8（连接串端保证）
        /// </summary>
        public async Task<int> CopyT_lidar_dataAsync(
            string processId,
            string lidarCode,
            DateTime detectTime,
            string dataPath,
            int sourceType,
            int dataType,
            CancellationToken cancellationToken = default)
        {
            const string sql = @"
INSERT INTO t_lidar_data (process_id, lidar_code, detect_time, data_path, source_type, data_type)
VALUES (@processId, @lidarCode, @detectTime, @dataPath, @sourceType, @dataType);";

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await using var cmd = new KdbndpCommand(sql, conn);
            cmd.Parameters.AddWithValue("processId", processId);
            cmd.Parameters.AddWithValue("lidarCode", (object?)lidarCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("detectTime", detectTime);
            cmd.Parameters.AddWithValue("dataPath", dataPath);
            cmd.Parameters.AddWithValue("sourceType", sourceType);
            cmd.Parameters.AddWithValue("dataType", dataType);

            var n = await cmd.ExecuteNonQueryAsync(cancellationToken);
            _logger.LogInformation("Kingbase t_lidar_data 插入：processId={ProcessId}, dataType={DataType}, affected={N}",
                processId, dataType, n);
            return n;
        }

        public async Task EnsureTableAsync(CancellationToken cancellationToken = default)
        {
            const string sql = @"
CREATE TABLE IF NOT EXISTS kb_t_demo_task (
    id            serial PRIMARY KEY,
    process_id    varchar(64)  NOT NULL,
    detect_time   timestamp    NOT NULL,
    data_path     text         NOT NULL,
    remark        text         NULL
);";

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            await conn.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));
            _logger.LogInformation("Kingbase 演示表 kb_t_demo_task 已就绪。");
        }

        /// <summary>
        /// 插入一条演示数据。
        /// 用 Dapper 的对象参数绑定 + RETURNING id，与 EF Core 8 + MySQL 等价的"自增返回"语义。
        /// </summary>
        public async Task<int> InsertAsync(
            string processId,
            DateTime detectTime,
            string dataPath,
            string? remark,
            CancellationToken cancellationToken = default)
        {
            const string sql = @"
INSERT INTO kb_t_demo_task (process_id, detect_time, data_path, remark)
VALUES (@ProcessId, @DetectTime, @DataPath, @Remark)
RETURNING id;";

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            var newId = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
                sql,
                new
                {
                    ProcessId  = processId,
                    DetectTime = detectTime,
                    DataPath   = dataPath,
                    Remark     = remark
                },
                cancellationToken: cancellationToken));
            _logger.LogInformation("Kingbase 插入成功：id={Id}, processId={ProcessId}", newId, processId);
            return newId;
        }

        /// <summary>
        /// 按 process_id 列出演示数据。
        /// Dapper 根据 <see cref="ColumnAttribute"/> 自动列名映射，
        /// 避免 snake_case ↔ PascalCase 手工别名。
        /// </summary>
        public async Task<List<DemoTask>> GetByProcessIdAsync(
            string processId,
            CancellationToken cancellationToken = default)
        {
            const string sql = @"
SELECT id, process_id, detect_time, data_path, remark
FROM kb_t_demo_task
WHERE process_id = @ProcessId
ORDER BY detect_time DESC;";

            await using var conn = await _connectionFactory.OpenAsync(cancellationToken);
            var rows = await conn.QueryAsync<DemoTask>(new CommandDefinition(
                sql,
                new { ProcessId = processId },
                cancellationToken: cancellationToken));
            return rows.AsList();
        }

        /// <summary>
        /// Dapper 通过 <see cref="ColumnAttribute"/> 完成"DB 列名 → C# 属性名"映射。
        /// </summary>
        [Table("kb_t_demo_task")]
        public class DemoTask
        {
            [Column("id")]
            public int Id { get; set; }

            [Column("process_id")]
            public string ProcessId { get; set; } = string.Empty;

            [Column("detect_time")]
            public DateTime DetectTime { get; set; }

            [Column("data_path")]
            public string DataPath { get; set; } = string.Empty;

            [Column("remark")]
            public string? Remark { get; set; }
        }
    }
}
