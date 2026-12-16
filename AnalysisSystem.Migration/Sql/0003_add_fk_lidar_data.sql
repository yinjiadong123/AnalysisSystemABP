-- ============================================================
-- 0003: 添加 t_lidar_data 外键约束
-- 描述: 建立 t_lidar_data -> t_detect_overview 的外键
--        确保子表行必须关联有效的主表任务
--        ON DELETE CASCADE：删除主表任务时自动清理子表数据
-- 日期: 2026-10-20
-- ============================================================

-- 1. 清理孤儿数据（外键建立的前置条件）
DO $$
DECLARE
    orphans INTEGER;
BEGIN
    SELECT COUNT(*) INTO orphans
    FROM t_lidar_data d
    WHERE NOT EXISTS (
        SELECT 1 FROM t_detect_overview o WHERE o.process_id = d.process_id
    );

    IF orphans > 0 THEN
        RAISE NOTICE '发现 % 条孤儿数据，清理中...', orphans;
        DELETE FROM t_lidar_data d
        WHERE NOT EXISTS (
            SELECT 1 FROM t_detect_overview o WHERE o.process_id = d.process_id
        );
        RAISE NOTICE '孤儿数据清理完成。';
    ELSE
        RAISE NOTICE '无孤儿数据，无需清理。';
    END IF;
END;
$$;

-- 2. 建立外键（幂等）
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conname = 'fk_lidar_data_overview'
    ) THEN
        ALTER TABLE t_lidar_data
        ADD CONSTRAINT fk_lidar_data_overview
        FOREIGN KEY (process_id)
        REFERENCES t_detect_overview(process_id)
        ON DELETE CASCADE;
        RAISE NOTICE '外键 fk_lidar_data_overview 建立成功。';
    ELSE
        RAISE NOTICE '外键已存在，跳过。';
    END IF;
END;
$$;

-- 3. 验证
DO $$
DECLARE
    fk_count INTEGER;
BEGIN
    SELECT COUNT(*) INTO fk_count
    FROM pg_constraint pk
    JOIN pg_class c ON c.oid = pk.conrelid
    WHERE c.relname = 't_lidar_data'
      AND pk.contype = 'f'
      AND pk.conname = 'fk_lidar_data_overview';
    IF fk_count = 1 THEN
        RAISE NOTICE '✓ 外键验证通过：fk_lidar_data_overview 已生效。';
    ELSE
        RAISE EXCEPTION '外键验证失败！';
    END IF;
END;
$$;
