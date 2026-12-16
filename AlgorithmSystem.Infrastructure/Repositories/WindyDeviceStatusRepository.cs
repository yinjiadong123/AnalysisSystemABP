using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Events;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EventBus.Local;

namespace AlgorithmSystem.Infrastructure.Repositories
{
    public class WindyDeviceStatusRepository : EfCoreRepository<WindyAnalysisSystemDbContext, WindyDeviceStatus, string>,
        IDetectionTaskRepository<WindyDeviceStatus>
    {
        private readonly ILogger<WindyDeviceStatusRepository> _logger;
        private readonly IDbContextProvider<WindyAnalysisSystemDbContext> _dbContextProvider;
        private readonly ILocalEventBus _localEventBus;

        public WindyDeviceStatusRepository(
            IDbContextProvider<WindyAnalysisSystemDbContext> dbContextProvider,
            ILocalEventBus localEventBus,
            ILogger<WindyDeviceStatusRepository> logger) : base(dbContextProvider)
        {
            _dbContextProvider = dbContextProvider;
            _logger = logger;
            _localEventBus= localEventBus;


        }

        public async Task<WindyDeviceStatus> GetAsync(string id, bool includeProcessedDatas = false)
        {
            var query = await GetQueryableAsync();
            return await query.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<WindyDeviceStatus>> GetListAsync(
            DateTime startTime,
            DateTime endTime,
            bool includeProcessedDatas = false)
        {
            _logger.LogInformation($"开始查询{startTime}-{endTime}设备状态列表...");

            var query = await GetQueryableAsync();
            query = query.IgnoreQueryFilters()
                .Where(x => x.CreateTime >= startTime && x.CreateTime <= endTime)
                .OrderByDescending(x => x.CreateTime);

            return await query.ToListAsync();
        }

        public async Task<int> GetCountByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            var query = await GetQueryableAsync();
            return await query
                .Where(x => x.CreateTime >= startTime && x.CreateTime <= endTime)
                .CountAsync();
        }

        public async Task<WindyDeviceStatus> GetTaskByProcessIdAsync(string processId, DateTime start, DateTime end, bool includeDatas = false)
        {
            var query = await GetQueryableAsync();
            return await query
                .IgnoreQueryFilters()
                .Where(x => x.LidarCode == processId && x.CreateTime >= start && x.CreateTime <= end)
                .OrderByDescending(x => x.CreateTime)
                .FirstOrDefaultAsync();
        }

        public new async Task<WindyDeviceStatus> InsertAsync(
            WindyDeviceStatus entity,
            bool autoSave = false,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("插入设备状态记录: {FileName}, {LidarCode}", entity.FileName, entity.LidarCode);

                var dbContext = await _dbContextProvider.GetDbContextAsync();
                var dbSet = dbContext.Set<WindyDeviceStatus>();

                await dbSet.AddAsync(entity, cancellationToken);

                if (autoSave)
                {
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
                await PublishDeviceStatusCreatedEventAsync(entity);
                _logger.LogInformation("设备状态记录插入成功: {Id}", entity.Id);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "插入设备状态记录失败: {FileName}", entity.FileName);
                throw;
            }
        }

        private async Task PublishDeviceStatusCreatedEventAsync(WindyDeviceStatus task)
        {
            if (_localEventBus != null && task != null)
            {
                await _localEventBus.PublishAsync(new WindyDeviceStatusCreatedEvent(task));
            }
        }
    }
}
