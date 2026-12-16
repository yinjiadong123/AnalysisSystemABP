
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace AnalysisSystem.Domain.Repositories
{
    public interface IDetectionTaskRepository<T> where T : class,IEntity<string>
    {
        // 1. 基础查询（不包含值对象）
        Task<T> GetAsync(string id, bool includeProcessedDatas = false);
        Task<List<T>> GetListAsync(
            DateTime startTime,
            DateTime endTime,
            bool includeProcessedDatas = false);

        // 2. 分页查询（不包含值对象）
        //Task<(List<DetectionTask> items, int totalCount)> GetPagedListAsync(
        //    DetectionTaskFilter filter,
        //    int skipCount,
        //    int maxResultCount,
        //    string sorting = null,
        //    bool includeProcessedDatas = false);

        // 3. 统计查询
        Task<int> GetCountByTimeRangeAsync(DateTime startTime, DateTime endTime);
        //Task<List<DetectionTaskStat>> GetStatsByTimeRangeAsync(DateTime startTime, DateTime endTime);

        // 4. 专门加载值对象的方法（按需加载）
        //Task<List<ProcessedData>> GetProcessedDatasAsync(string detectionTaskId);
        //Task<List<ProcessedData>> GetProcessedDatasByTimeRangeAsync(
            //string detectionTaskId, DateTime startTime, DateTime endTime);
        

        Task<T> GetTaskByProcessIdAsync(string processId, DateTime start, DateTime end,bool includeDatas=false);


        Task<T> InsertAsync(
        T entity,
        bool autoSave = false,
        CancellationToken cancellationToken = default);

        /// <summary>
        /// 批量插入：一次写入多条任务及其明细，减少数据库往返。
        /// 默认实现为逐条插入，仓储实现应覆写为真正的批量写入。
        /// </summary>
        async Task InsertBatchAsync(
            IEnumerable<T> entities,
            CancellationToken cancellationToken = default)
        {
            if (entities == null) return;
            foreach (var entity in entities)
            {
                if (entity != null)
                    await InsertAsync(entity, true, cancellationToken);
            }
        }
    }
}
