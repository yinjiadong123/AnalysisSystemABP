using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using AlgorithmSystem.Infrastructure.Repositories.Kingbase;
using AnalysisSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace AnalysisSystem.HttpApi.Controllers
{
    /// <summary>
    /// Kingbase 直连链路 HTTP 入口（方案 C + Dapper）。
    /// 用于演示：连接人大金仓 V009R001，建表 / 插入 / 查询。
    /// </summary>
    [Route("api/v1/kingbase")]
    public class KingbaseController : AbpController
    {
        private readonly KingbaseSampleAppService _appService;

        public KingbaseController(KingbaseSampleAppService appService)
        {
            _appService = appService;
        }

        /// <summary>
        /// 建演示表（一次性）。
        /// </summary>
        [HttpPost("ensure-table")]
        public async Task EnsureTableAsync()
        {
            await _appService.EnsureTableAsync();
        }

        /// <summary>
        /// 写入一条演示数据。
        /// </summary>
        [HttpPost("insert")]
        public async Task<int> InsertAsync(
            [FromQuery] string processId,
            [FromQuery] string dataPath,
            [FromQuery] string? remark = null)
        {
            return await _appService.InsertAsync(processId, dataPath, remark);
        }

        /// <summary>
        /// 按 processId 查演示数据。
        /// </summary>
        [HttpGet("by-process")]
        public async Task<ListResultDto<KingbaseDetectionTaskRepository.DemoTask>> GetByProcessIdAsync(
            [FromQuery] string processId)
        {
            var rows = await _appService.GetByProcessIdAsync(processId);
            return new ListResultDto<KingbaseDetectionTaskRepository.DemoTask>(rows);
        }
    }
}
