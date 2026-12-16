using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using AlgorithmSystem.Infrastructure.Repositories.Kingbase;
using Microsoft.Extensions.Logging;

namespace AnalysisSystem.Application.Services
{
    /// <summary>
    /// 演示：暴露一个走 Kingbase 直连的接口。
    /// 与现有 WindyDetectionTaskAppService 走的是两条独立路径：
    /// - 现有链路：DetectionTaskAppServiceFactory → MySQL（EF Core 8 / Pomelo）
    /// - 本链路：KingbaseSampleAppService → KingbaseES V009R001（Kdbndp_V9）
    /// </summary>
    public class KingbaseSampleAppService : ApplicationService
    {
        private readonly KingbaseDetectionTaskRepository _repository;
        private readonly ILogger<KingbaseSampleAppService> _logger;

        public KingbaseSampleAppService(
            KingbaseDetectionTaskRepository repository,
            ILogger<KingbaseSampleAppService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// 建演示表（一次性）。
        /// </summary>
        public async Task EnsureTableAsync()
        {
            await _repository.EnsureTableAsync();
            _logger.LogInformation("KingbaseSampleAppService.EnsureTableAsync 成功。");
        }

        /// <summary>
        /// 写入一条演示数据。
        /// </summary>
        public async Task<int> InsertAsync(string processId, string dataPath, string? remark = null)
        {
            return await _repository.InsertAsync(
                processId,
                DateTime.UtcNow,
                dataPath,
                remark);
        }

        /// <summary>
        /// 按 processId 查演示数据。
        /// </summary>
        public async Task<List<KingbaseDetectionTaskRepository.DemoTask>> GetByProcessIdAsync(string processId)
        {
            return await _repository.GetByProcessIdAsync(processId);
        }
    }
}
