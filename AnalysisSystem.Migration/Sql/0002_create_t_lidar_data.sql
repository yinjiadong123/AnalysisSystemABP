-- ============================================================
-- 0002: 创建 t_lidar_data 子表
-- 描述: Windy 测风雷达原始数据子表（对应 MySQL t_lidar_data）
--        主键 = (process_id, detect_time, source_type, data_type)
--        外键 -> t_detect_overview(process_id) ON DELETE CASCADE
-- 日期: 2026-10-20
-- ============================================================

CREATE TABLE IF NOT EXISTS t_lidar_data (
    process_id    varchar(255)  NOT NULL,
    lidar_code    varchar(50)   NULL,
    detect_time   timestamp     NOT NULL,
    data_path     text          NOT NULL,
    source_type   smallint      NOT NULL DEFAULT 0,
    data_type     integer       NOT NULL,
    -- 主键 = 业务唯一约束
    CONSTRAINT pk_t_lidar_data PRIMARY KEY (process_id, detect_time, source_type, data_type)
);

-- 唯一索引（与主键列相同，Kingbase/PG 兼容 ON CONFLICT 识别）
CREATE UNIQUE INDEX IF NOT EXISTS FK_time
    ON t_lidar_data (process_id, detect_time, source_type, data_type);

-- 常用查询路径索引
CREATE INDEX IF NOT EXISTS ix_lidar_data_process_id
    ON t_lidar_data (process_id);

CREATE INDEX IF NOT EXISTS ix_lidar_data_detect_time
    ON t_lidar_data (detect_time);

COMMENT ON TABLE t_lidar_data IS 'Windy 测风雷达原始数据子表';
COMMENT ON COLUMN t_lidar_data.process_id IS '外键 -> t_detect_overview(process_id)';
COMMENT ON COLUMN t_lidar_data.lidar_code IS '雷达编码';
COMMENT ON COLUMN t_lidar_data.detect_time IS '探测时间戳';
COMMENT ON COLUMN t_lidar_data.data_path IS '文件相对路径（\数据来源\年\月\日\文件）';
COMMENT ON COLUMN t_lidar_data.source_type IS '数据来源类型：0=产品数据 1=基数据算法';
COMMENT ON COLUMN t_lidar_data.data_type IS '数据类型';
