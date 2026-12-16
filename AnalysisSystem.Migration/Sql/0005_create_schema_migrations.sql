-- ============================================================
-- 0005: 创建 schema_migrations 版本追踪表
-- 描述: 记录已执行的迁移版本，确保幂等和可追溯
--       由 MigrationRunner 在首次执行时自动创建
-- 日期: 2026-10-20
-- ============================================================

CREATE TABLE IF NOT EXISTS schema_migrations (
    version        varchar(50)   NOT NULL PRIMARY KEY,
    description    text          NOT NULL,
    applied_at     timestamp     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    execution_ms   integer      NOT NULL,
    checksum       varchar(64)  NOT NULL,
    scripts_hash   varchar(64)   NOT NULL,
    applied_by     varchar(100) NOT NULL DEFAULT CURRENT_USER
);

COMMENT ON TABLE schema_migrations IS 'Kingbase 数据库迁移版本记录表';
COMMENT ON COLUMN schema_migrations.version IS '迁移版本号（4位数字，如 0001）';
COMMENT ON COLUMN schema_migrations.description IS '迁移描述';
COMMENT ON COLUMN schema_migrations.applied_at IS '执行时间';
COMMENT ON COLUMN schema_migrations.execution_ms IS '执行耗时（毫秒）';
COMMENT ON COLUMN schema_migrations.checksum IS '当前批 SQL 文件的 SHA-256 校验和（防止脚本被修改）';
COMMENT ON COLUMN schema_migrations.scripts_hash IS '所有已应用迁移文件的合并 SHA-256（防止跳过版本）';
COMMENT ON COLUMN schema_migrations.applied_by IS '执行人';

CREATE INDEX IF NOT EXISTS ix_schema_migrations_applied_at
    ON schema_migrations (applied_at DESC);
