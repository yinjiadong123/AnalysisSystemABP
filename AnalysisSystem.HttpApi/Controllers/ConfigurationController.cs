using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Volo.Abp.AspNetCore.Mvc;

namespace AnalysisSystem.HttpApi.Controllers
{
    /// <summary>
    /// 应用配置管理 API
    /// </summary>
    [Route("api/v1/configuration")]
    [ApiController]
    [Produces("application/json")]
    public class ConfigurationController : AbpController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IAlgorithmService<DetectionTask> _algorithmService;
        private readonly ILogger<ConfigurationController> _logger;
        public ConfigurationController(IConfigurationService configurationService, IAlgorithmService<DetectionTask> algorithmService, ILogger<ConfigurationController> logger)
        {
            _configurationService = configurationService;
            _algorithmService = algorithmService;
            _logger= logger;
        }

        /// <summary>
        /// 获取全部应用配置
        /// </summary>
        [HttpGet]
        [Route("")]
        [ProducesResponseType(typeof(AppSettingDto), 200)]
        public async Task<ActionResult<AppSettingDto>> GetAppSettingsAsync()
        {
            var dto = await _configurationService.GetAppSettingDtoAsync();
            return Ok(dto);
        }

        /// <summary>
        /// 获取文件监控配置
        /// </summary>
        [HttpGet]
        [Route("file-paths")]
        [ProducesResponseType(typeof(FilePathSettingsDto), 200)]
        public async Task<ActionResult<FilePathSettingsDto>> GetFilePathSettingsAsync()
        {
            var dto = await _configurationService.GetFilePathSettingDtoAsync();
            return Ok(dto);
        }

        /// <summary>
        /// 更新全部应用配置
        /// </summary>
        [HttpPut]
        [Route("")]
        [ProducesResponseType(typeof(AppSettingDto), 200)]
        public async Task<ActionResult<AppSettingDto>> UpdateAppSettingsAsync([FromBody] AppSettingDto dto)
        {
            if (dto == null) return BadRequest("请求体不能为空");
            await _configurationService.UpdateAppSettingsFromDtoAsync(dto);

            // 返回更新后的最新配置
            var result = await _configurationService.GetAppSettingDtoAsync();
            return Ok(result);
        }

        /// <summary>
        /// 更新文件监控配置
        /// </summary>
        [HttpPut]
        [Route("file-paths")]
        [ProducesResponseType(typeof(FilePathSettingsDto), 200)]
        public async Task<ActionResult<FilePathSettingsDto>> UpdateFilePathSettingsAsync([FromBody] FilePathSettingsDto dto)
        {
            if (dto == null) return BadRequest("请求体不能为空");
            await _configurationService.UpdateFilePathSettingsFromDtoAsync(dto);

            var result = await _configurationService.GetFilePathSettingDtoAsync();
            return Ok(result);
        }

        /// <summary>
        /// 重置为默认配置
        /// </summary>
        [HttpPost]
        [Route("reset")]
        public async Task<ActionResult<AppSettingDto>> ResetToDefaultsAsync()
        {
            await _configurationService.ResetToDefaultsAsync();
            var result = await _configurationService.GetAppSettingDtoAsync();
            return Ok(result);
        }

        /// <summary>
        /// 获取算法参数（字符串） - 返回 text/plain
        /// </summary>
        [HttpGet]
        [Route("algorithm-parameters")]
        [Produces("text/plain")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<ActionResult> GetAlgorithmParameterAsync()
        {
            var value = await _algorithmService.GetAlgorithmParamatersString() ?? string.Empty;
            return Content(value, "text/plain; charset=utf-8");
        }

        /// <summary>
        /// 设置算法参数（字符串） - 接收 text/plain 请求体
        /// </summary>
        /// <param name="value">参数值（请求体为字符串原文）</param>
        [HttpPut]
        [Route("algorithm-parameters")]
        [Consumes("text/plain", "application/json", "application/octet-stream", "application/xml")]
        [Produces("text/plain")]
        [ProducesResponseType(typeof(bool), 200)]
        public async Task<ActionResult> SetAlgorithmParameterAsync([FromBody] string value)
        {
            try
            {
                _logger.LogInformation($"接收到算法参数更新指令，参数内容：{value}");
                var res = await _algorithmService.UpdateAlgorithmParamaters(value ?? string.Empty);
                return Content(res ? "true" : "false", "text/plain; charset=utf-8");
            }
            catch (Exception e)
            {
                _logger.LogError($"参数更新失败！{e.Message}");
                return Content("false", "text/plain; charset=utf-8");
            }
        }
    }
}