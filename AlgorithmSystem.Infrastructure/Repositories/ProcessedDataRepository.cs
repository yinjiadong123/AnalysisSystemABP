using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace AlgorithmSystem.Infrastructure.Repositories
{
    //public class ProcessedDataRepository : EfCoreRepository<AnalysisSystemDbContext, ProcessedData, Guid>, IProcessedDataRepository
    //{
    //    public ProcessedDataRepository(IDbContextProvider<AnalysisSystemDbContext> dbContextProvider) : base(dbContextProvider)
    //    {
    //    }

    //    public async Task<int> AddProcessDatasAsync(List<ProcessedData> processedDatas)
    //    {
    //        //throw new NotImplementedException();
    //        try
    //        {  // 使用 GetDbContextAsync() 替代 DbContext 属性
    //            var dbContext = await GetDbContextAsync();

    //            // 方法1：直接添加并保存
    //            await dbContext.Set<ProcessedData>().AddRangeAsync(processedDatas);
    //            var result = await dbContext.SaveChangesAsync();
    //            return result;
    //        }
    //        catch (Exception ex)
    //        {
    //            // 记录日志或重新抛出
    //            throw new DbUpdateException($"批量添加处理数据失败: {ex.Message}", ex);
    //        }
    //    }

    //    public async Task<List<ProcessedData>> GetByProcessedIDAsync(string processId)
    //    {
    //        var query = await GetQueryableAsync();
    //        query = query.IgnoreQueryFilters() // ✅ 先忽略所有查询过滤器
    //                     .Where(x => x.ProcessID == processId)
    //            .OrderByDescending(x => x.DetectTime);
    //        return await query.ToListAsync();

    //    }


    //}
}
