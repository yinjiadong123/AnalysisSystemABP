using AlgorithmEx.Model;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Events;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.Domain.ValueObjects;
using AnalysisSystem.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EventBus.Local;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace AlgorithmSystem.Infrastructure.Repositories
{
    public class WindyDetectionTaskRepository : EfCoreRepository<WindyAnalysisSystemDbContext, WindyDetectionTask, string>,
    IDetectionTaskRepository<WindyDetectionTask>
    {
        private readonly ILogger<WindyDetectionTaskRepository> _logger;
        private readonly IDbContextProvider<WindyAnalysisSystemDbContext> dbContextProvider1;
        private readonly ILocalEventBus _localEventBus;

        public WindyDetectionTaskRepository(IDbContextProvider<WindyAnalysisSystemDbContext> dbContextProvider,
            ILocalEventBus localEventBus,
            ILogger<WindyDetectionTaskRepository> logger) : base(dbContextProvider)
        {
            _localEventBus = localEventBus;
            dbContextProvider1 = dbContextProvider;
            _logger = logger;
        }

        public async Task<WindyDetectionTask> GetAsync(string id, bool includeProcessedDatas = false)
        {
            var query = (await dbContextProvider1.GetDbContextAsync()).DetectionTasks.AsQueryable();

            if (includeProcessedDatas)
            {
                query = query.Include(x => x.WindyRawDatas);
            }

            return await query.FirstOrDefaultAsync(x => x.ProcessId == id);
            //throw new NotImplementedException();
        }

        public async Task<List<WindyDetectionTask>> GetByDeviceIdAsync(string deviceId, DateTime? startTime = null, DateTime? endTime = null, bool includeDetails = false)
        {
            _logger.LogInformation($"开始查询设备 {deviceId} 的检测任务...");

            var query = await GetQueryableAsync();
            query = query.IgnoreQueryFilters()
                .OrderByDescending(x => x.StartTime);
            return await query.ToListAsync();
        }

        public async Task<int> GetCountByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            return (await dbContextProvider1.GetDbContextAsync()).DetectionTasks
             .Where(x => x.StartTime >= startTime &&
                         x.StartTime <= endTime).Count();
        }

        public async Task<List<WindyDetectionTask>> GetListAsync(DateTime startTime, DateTime endTime, bool includeProcessedDatas = false)
        {
            _logger.LogInformation($"开始查询{startTime}-{endTime}任务列表...");

            var query = await GetQueryableAsync();
            query = query.IgnoreQueryFilters()
                .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                .OrderByDescending(x => x.StartTime);
                //.Take(5);

            if (includeProcessedDatas)
            {
                return await query.ToListAsync();
            }
            else
            {
                var tasks = await query
                    .Select(x => new WindyDetectionTask(
                        x.ProcessId,
                        x.DetectMode,
                        x.StartTime,
                        x.EndTime,
                        x.StartAngle,
                        x.EndAngle,
                        x.StepAngle
                    ))
                    .AsNoTracking()
                    .ToListAsync();

                return tasks;
            }
        }

        
       
        public async Task<WindyDetectionTask> TaskExistAsync(string processId)
        {
            var query = await GetQueryableAsync();
            var res = await query
                 .IgnoreQueryFilters()
                 .Where(x => x.ProcessId == processId)
                 .OrderByDescending(x => x.StartTime)
                  .Select(x => new WindyDetectionTask
                  (
                      x.ProcessId,
                        x.DetectMode,
                        x.StartTime,
                        x.EndTime,
                        x.StartAngle,
                        x.EndAngle,
                        x.StepAngle
                  ))
         .AsNoTracking()
                 .ToListAsync();
            return res.FirstOrDefault();
        }

        public override async Task<WindyDetectionTask> InsertAsync(
            WindyDetectionTask entity,
            bool autoSave = false,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var _dbContext = await dbContextProvider1.GetDbContextAsync();
                var taskExist = await GetTaskByProcessIdAsync(entity.ProcessId, DateTime.MinValue, DateTime.MaxValue);

                // 只保存“任务概览”到任务表，WindyRawDatas 按批插入/追加
                var taskToSave = new WindyDetectionTask(
                    entity.ProcessId,
                    entity.DetectMode,
                    entity.StartTime,
                    entity.EndTime,
                    entity.StartAngle,
                    entity.EndAngle,
                    entity.StepAngle);

                int batchSize = 5;

                if (entity.WindyRawDatas != null && entity.WindyRawDatas.Count > 0)
                {
                    for (int i = 0; i < entity.WindyRawDatas.Count; i += batchSize)
                    {
                        var batch = entity.WindyRawDatas.Skip(i).Take(batchSize).ToList();

                        if (taskExist == null)
                        {
                            taskToSave.WindyRawDatas = batch;
                            taskExist = await base.InsertAsync(taskToSave, autoSave, cancellationToken);
                        }
                        else
                        {
                            if (taskExist.WindyRawDatas == null)
                            {
                                taskExist.WindyRawDatas = new List<WindyRawData>();
                            }
                            foreach (var d in batch)
                            {
                                taskExist.WindyRawDatas.Add(d);
                            }
                            taskExist.EndTime = entity.EndTime;
                            await _dbContext.SaveChangesAsync(cancellationToken);
                        }
                    }
                }
                else
                {
                    // 没有明细数据，也要确保任务本身存在，避免后续事件 task==null
                    if (taskExist == null)
                    {
                        taskExist = await base.InsertAsync(taskToSave, autoSave, cancellationToken);
                    }
                }

                await PublishDetectionTaskCreatedEventAsync(taskExist);
                return taskExist;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "插入DetectionTask失败: {ProcessId}", entity.Id);
                return null;
            }
        }

        private async Task PublishDetectionTaskCreatedEventAsync(WindyDetectionTask task)
        {
            if (_localEventBus != null && task != null)
            {
                await _localEventBus.PublishAsync(new WindyDetectionTaskCreatedEvent(task));
            }
        }

        /// <summary>
        /// 批量写入任务及其明细：
        ///   1) 批内按 ProcessId 合并去重；
        ///   2) 一次查询已存在任务（替代逐条 GetTaskByProcessIdAsync）；
        ///   3) 新任务 AddRange + 单次 SaveChanges，减少数据库往返。
        /// </summary>
        public async Task InsertBatchAsync(
            IEnumerable<WindyDetectionTask> entities,
            CancellationToken cancellationToken = default)
        {
            var list = entities?
                .Where(e => e != null && !string.IsNullOrWhiteSpace(e.ProcessId))
                .ToList();
            if (list == null || list.Count == 0) return;

            // 同一批次内相同 ProcessId 合并，避免重复主键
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

            var dbContext = await dbContextProvider1.GetDbContextAsync();
            var processIds = incoming.Keys.ToList();

            // 一次查询替代逐条查询
            var existing = await dbContext.DetectionTasks
                .IgnoreQueryFilters()
                .Include(x => x.WindyRawDatas)
                .Where(x => processIds.Contains(x.ProcessId))
                .ToListAsync(cancellationToken);
            var existingMap = existing
                .GroupBy(x => x.ProcessId)
                .ToDictionary(g => g.Key, g => g.First());

            var toInsert = new List<WindyDetectionTask>();
            var affected = new List<WindyDetectionTask>();

            foreach (var pair in incoming)
            {
                if (existingMap.TryGetValue(pair.Key, out var taskExist))
                {
                    // 已存在：追加明细（EF 会在一次 SaveChanges 中统一插入）
                    taskExist.WindyRawDatas ??= new List<WindyRawData>();
                    foreach (var raw in pair.Value.WindyRawDatas ?? Enumerable.Empty<WindyRawData>())
                        taskExist.WindyRawDatas.Add(raw);
                    if (pair.Value.EndTime > taskExist.EndTime) taskExist.EndTime = pair.Value.EndTime;
                    affected.Add(taskExist);
                }
                else
                {
                    // 新任务：只保存“任务概览”，明细走导航属性
                    var taskToSave = new WindyDetectionTask(
                        pair.Value.ProcessId,
                        pair.Value.DetectMode,
                        pair.Value.StartTime,
                        pair.Value.EndTime,
                        pair.Value.StartAngle,
                        pair.Value.EndAngle,
                        pair.Value.StepAngle)
                    {
                        LidarCode = pair.Value.LidarCode,
                        Remark = pair.Value.Remark,
                        WindyRawDatas = pair.Value.WindyRawDatas ?? new List<WindyRawData>()
                    };
                    toInsert.Add(taskToSave);
                    affected.Add(taskToSave);
                }
            }

            if (toInsert.Count > 0)
            {
                await dbContext.DetectionTasks.AddRangeAsync(toInsert, cancellationToken);
            }

            // 单次提交
            await dbContext.SaveChangesAsync(cancellationToken);

            foreach (var task in affected)
            {
                await PublishDetectionTaskCreatedEventAsync(task);
            }
        }

       

        public async Task<WindyDetectionTask> GetTaskByProcessIdAsync(string processId, DateTime start, DateTime end, bool includeDatas = false)
        {
            var _dbContext = await dbContextProvider1.GetDbContextAsync();

            var query = _dbContext.DetectionTasks.AsQueryable();
            var task = await query
                 .IgnoreQueryFilters()
                 .Where(x => x.ProcessId == processId )
                 .OrderByDescending(x => x.StartTime)
                 .FirstOrDefaultAsync();

            if (task != null && includeDatas)
            {
                try
                {
                    await _dbContext.Entry(task)
                                .Collection(x => x.WindyRawDatas)
                                .Query()
                                .Where(x => x.detect_time >= start && x.detect_time <= end)
                                .OrderBy(x => x.detect_time)
                                .LoadAsync();
                }
                catch (Exception e)
                {
                    _logger.LogInformation($"查询 {processId} 的检测任务失败！{e.Message}");
                    //throw;
                }
            }

            return task;

        }
    }
}
