-- ============================================================
-- 0004: 创建 t_device_status 表
-- 描述: Windy 测风雷达设备状态记录表
--       （对应 MySQL AnalysisSystemWindy 库中的 t_device_status）
-- 日期: 2026-10-20
-- ============================================================

CREATE TABLE IF NOT EXISTS t_device_status (
    id          serial PRIMARY KEY,
    lidar_code  varchar(50)  NOT NULL,
    status_info text          NOT NULL,
    created_at  timestamp     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at timestamp     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS ix_device_status_lidar_code
    ON t_device_status (lidar_code);

CREATE INDEX IF NOT EXISTS ix_device_status_created_at
    ON t_device_status (created_at DESC);

COMMENT ON TABLE t_device_status IS 'Windy 测风雷达设备状态记录表';
COMMENT ON COLUMN t_device_status.id IS '主键自增';
COMMENT ON COLUMN t_device_status.lidar_code IS '雷达编码';
COMMENT ON COLUMN t_device_status.status_info IS '状态信息（XML 序列化字符串，经 GZip 压缩）';
COMMENT ON COLUMN t_device_status.created_at IS '创建时间';
COMMENT ON COLUMN t_device_status.updated_at IS '更新时间';
