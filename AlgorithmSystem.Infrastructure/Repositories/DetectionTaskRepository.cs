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
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EventBus.Local;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace AlgorithmSystem.Infrastructure.Repositories
{
    public class DetectionTaskRepository : EfCoreRepository<AnalysisSystemDbContext, DetectionTask, string>,
    IDetectionTaskRepository<DetectionTask>
    {
        private readonly ILogger<DetectionTaskRepository> _logger;
        private readonly IDbContextProvider<AnalysisSystemDbContext> dbContextProvider1;
        private readonly ILocalEventBus _localEventBus;

        public DetectionTaskRepository(IDbContextProvider<AnalysisSystemDbContext> dbContextProvider,
            ILocalEventBus localEventBus,
            ILogger<DetectionTaskRepository> logger) : base(dbContextProvider)
        {
            _localEventBus = localEventBus;
            dbContextProvider1 = dbContextProvider;
            _logger = logger;
        }

        public async Task<DetectionTask> GetAsync(string id, bool includeProcessedDatas = false)
        {
            var query = (await dbContextProvider1.GetDbContextAsync()).DetectionTasks.AsQueryable();

            if (includeProcessedDatas)
            {
                query = query.Include(x => x.ProcessedDatas);
            }

            return await query.FirstOrDefaultAsync(x => x.ProcessId == id);
        }

        public async Task<List<DetectionTask>> GetByDeviceIdAsync(string deviceId, DateTime? startTime = null, DateTime? endTime = null, bool includeDetails = false)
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

        public async Task<List<DetectionTask>> GetListAsync(DateTime startTime, DateTime endTime, bool includeProcessedDatas = false)
        {
            _logger.LogInformation($"开始查询{startTime}-{endTime}任务列表...");

            var query = await GetQueryableAsync();
            query = query.IgnoreQueryFilters()
                .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                .OrderByDescending(x => x.StartTime);

            if (includeProcessedDatas)
            {
                return await query.ToListAsync();
            }
            else
            {
                var tasks = await query
                    .Select(x => new DetectionTask(
                        x.ProcessId,
                        x.DetectMode,
                        x.FullAngle,
                        x.StartTime,
                        x.EndTime,
                        null,
                        null
                    ))
                    .AsNoTracking()
                    .ToListAsync();

                return tasks;
            }
        }

        public async Task<List<ProcessedData>> GetProcessedDatasAsync(string detectionTaskId)
        {
            var task = await (await dbContextProvider1.GetDbContextAsync()).DetectionTasks
                .Include(x => x.ProcessedDatas)
                .FirstOrDefaultAsync(x => x.Id == detectionTaskId);

            return task?.ProcessedDatas.ToList() ?? new List<ProcessedData>();
        }

        public async Task<List<ProcessedData>> GetProcessedDatasByTimeRangeAsync(string processId, DateTime startTime, DateTime endTime)
        {
            var task = await (await dbContextProvider1.GetDbContextAsync()).DetectionTasks
            .Include(x => x.ProcessedDatas)
            .FirstOrDefaultAsync(x => x.Id == processId);

            if (task == null)
                return new List<ProcessedData>();

            return task.ProcessedDatas
                .Where(p => p.DetectTime >= startTime && p.DetectTime <= endTime)
                .OrderBy(p => p.DetectTime)
                .ToList();
        }

        public async Task<DetectionTask> GetWithProcessedDatasAsync(string processId)
        {
            return await (await dbContextProvider1.GetDbContextAsync()).DetectionTasks
            .Include(x => x.ProcessedDatas)
            .FirstOrDefaultAsync(x => x.Id == processId);
        }

        public async Task<DetectionTask> TaskExistAsync(string processId)
        {
            var query = await GetQueryableAsync();
            var res = await query
                 .IgnoreQueryFilters()
                 .Where(x => x.ProcessId == processId)
                 .OrderByDescending(x => x.StartTime)
                  .Select(x => new DetectionTask
                  (
                       x.ProcessId,
                      x.DetectMode,
                      x.FullAngle,
                      x.StartTime,
                      x.EndTime,
                      null,
                      null
                  ))
         .AsNoTracking()
                 .ToListAsync();
            return res.FirstOrDefault();
        }

        public override async Task<DetectionTask> InsertAsync(
            DetectionTask entity,
            bool autoSave = false,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var _dbContext = await dbContextProvider1.GetDbContextAsync();
                var taskExist = await GetTaskByProcessIdAsync(entity.ProcessId, DateTime.MinValue, DateTime.MaxValue);
                var processedDatas_temp = new DetectionTask(entity.ProcessId, entity.DetectMode, entity.FullAngle, entity.StartTime, entity.EndTime, null);

                int batchSize = 5;

                if (entity.DetectMode != SCAN_MODE.STILL.ToString())
                {
                    for (int i = 0; i < entity.ProcessedDatas.Count; i += batchSize)
                    {
                        var batch = entity.ProcessedDatas.Skip(i).Take(batchSize).ToList();
                        if (taskExist == null)
                        {
                            processedDatas_temp.SetProcessedDatas(batch);
                            taskExist = await base.InsertAsync(processedDatas_temp, autoSave);
                            
                            
                        }
                        else
                        {
                            _dbContext.Attach(taskExist);
                            taskExist.AddProcessedDatas(batch);
                            taskExist = await base.UpdateAsync(taskExist, true);
                        }
                    }
                    await PublishDetectionTaskCreatedEventAsync(taskExist);
                }
                else
                {
                    for (int i = 0; i < entity.StillDatas.Count; i += batchSize)
                    {
                        var batch = entity.StillDatas.Skip(i).Take(batchSize).ToList();
                        if (taskExist == null)
                        {
                            processedDatas_temp.SetProcessedDatas(null, batch);
                            taskExist = await base.InsertAsync(processedDatas_temp, autoSave);
                            
                            await PublishDetectionTaskCreatedEventAsync(taskExist);
                        }
                        else
                        {
                            _dbContext.Attach(taskExist);
                            taskExist.AddProcessedDatas(null,batch);
                            taskExist = await base.UpdateAsync(taskExist, true);
                        }
                    }
                }

                return taskExist;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "插入DetectionTask失败: {ProcessId}", entity.Id);
                return null;
            }
        }

        private async Task PublishDetectionTaskCreatedEventAsync(DetectionTask task)
        {
            if (_localEventBus != null)
            {
                await _localEventBus.PublishAsync(new DetectionTaskCreatedEvent(task));
            }
        }

        private async Task InsertProcessedDatasWithEfCoreAsync(
            string taskId,
            List<ProcessedData> batch,
            CancellationToken cancellationToken)
        {
            var _dbContext = await dbContextProvider1.GetDbContextAsync();
            var task = await _dbContext.DetectionTasks.FindAsync(new object[] { taskId }, cancellationToken);
            if (task == null)
                throw new InvalidOperationException($"任务 {taskId} 不存在");

            foreach (var data in batch)
            {
                task.ProcessedDatas.Add(data);
            }

            _dbContext.ChangeTracker.Clear();
            _dbContext.Attach(task);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<DetectionTask> GetTaskByProcessIdAsync(string processId, DateTime start, DateTime end, bool includeDatas = false)
        {
            var query = await GetQueryableAsync();
            var res = await query
                 .IgnoreQueryFilters()
                 .Where(x => x.ProcessId == processId)
                 .OrderByDescending(x => x.StartTime)
                  .Select(x => new DetectionTask
                  (
                       x.ProcessId,
                      x.DetectMode,
                      x.FullAngle,
                      x.StartTime,
                      x.EndTime,
                      x.ProcessedDatas,
                      x.StillDatas
                  ))
         .AsNoTracking()
         .ToListAsync();
            var task= res.FirstOrDefault();
            if (task!=null&&includeDatas)
            {
                var _dbContext = await dbContextProvider1.GetDbContextAsync();
                if (task.DetectMode != SCAN_MODE.STILL.ToString())
                {
                  var tasks= await _dbContext.DetectionTasks.Include(x => x.ProcessedDatas)
             .Where(p => p.ProcessId == processId &&
                         p.StartTime >= start &&
                         p.EndTime <= end)
             .OrderBy(p => p.StartTime)
             .ToListAsync();
                    task= tasks.FirstOrDefault();
                }
                else
                {
                    var tasks = await _dbContext.DetectionTasks.Include(x => x.StillDatas)
            .Where(p => p.ProcessId == processId && 
                        p.StartTime >= start &&
                        p.EndTime <= end)
            .OrderBy(p => p.StartTime)
            .ToListAsync();
                    task = tasks.FirstOrDefault();
                }
            }
            return task;
        }
    }
}
