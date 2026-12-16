-- ============================================================
-- 0001: 创建 t_detect_overview 主表
-- 描述: Windy 测风雷达任务概览表（对应 MySQL t_detect_overview）
-- 日期: 2026-10-20
-- ============================================================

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
);

CREATE INDEX IF NOT EXISTS ix_overview_lidar_code
    ON t_detect_overview (lidar_code);

CREATE INDEX IF NOT EXISTS ix_overview_start_time
    ON t_detect_overview (start_time, end_time);

COMMENT ON TABLE t_detect_overview IS 'Windy 测风雷达任务概览表';
COMMENT ON COLUMN t_detect_overview.process_id IS '任务进程ID（主键）';
COMMENT ON COLUMN t_detect_overview.lidar_code IS '雷达编码';
COMMENT ON COLUMN t_detect_overview.detect_mode IS '探测模式（如 ppi / rhi）';
COMMENT ON COLUMN t_detect_overview.start_time IS '任务开始时间';
COMMENT ON COLUMN t_detect_overview.end_time IS '任务结束时间';
COMMENT ON COLUMN t_detect_overview.start_angle IS '起始角度（°）';
COMMENT ON COLUMN t_detect_overview.end_angle IS '终止角度（°）';
COMMENT ON COLUMN t_detect_overview.interval_angle IS '步进角度（°）';
COMMENT ON COLUMN t_detect_overview.remark IS '备注';
