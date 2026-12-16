using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using AlgorithmEx.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace AnalysisSystem.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IConfigurationService _configService;
        private readonly IDetectionTaskAppServiceFactory _appServiceFactory;
        private readonly ILogger<MainViewModel> _logger;

        public string Name => "新分析软件";

        [ObservableProperty]
        private ObservableCollection<DetectionTaskDtoBase> _tasks = new();

        public MainViewModel(
            IConfigurationService configService,
            IDetectionTaskAppServiceFactory appServiceFactory,
            ILogger<MainViewModel> logger)
        {
            _configService = configService;
            _appServiceFactory = appServiceFactory;
            _logger = logger;
        }

        [RelayCommand]
        private async void GetProcessDataAsync()
        {
            try
            {
                var radarType = _configService.GetRadarType();
                var appService = _appServiceFactory.GetAppService(radarType);
                //await appService.GetByDeviceAsync("");

                DetectionTaskDtoBase dto = radarType == LIDARTYPE.Windy
                    ? new WindyDetectionTaskDto()
                    : new DetectionTaskDto();

                dto.ProcessId = "";
                dto.StartTime = DateTime.Now.Date;
                dto.EndTime = DateTime.Now.Date.AddDays(1);
                dto.DetectMode = "STILL";

                _tasks.Add(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取处理数据失败");
            }
        }

        [RelayCommand]
        private async Task RefreshProcessList()
        {
            try
            {
                var radarType = _configService.GetRadarType();
                var appService = _appServiceFactory.GetAppService(radarType);
                var result = await appService.GetListAsync(DateTime.MinValue, DateTime.MaxValue, false);

                _tasks.Clear();
                foreach (var item in result.Items)
                {
                    _tasks.Add(item as DetectionTaskDtoBase);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新任务列表失败");
            }
        }
        private int selectedProcessIndex = -1;

        public int SelectedProcessIndex
        {
            get
            {
                return selectedProcessIndex;
            }

            set
            {
                if (selectedProcessIndex != value)
                {
                    selectedProcessIndex = value;
                    OnPropertyChanged();
                    
                    // 使用 Fire-and-Forget 模式调用异步方法
                    _ = LoadTaskDataAsync();
                }
            }
        }

        public DetectionTaskDtoBase SelectedTask
        {
            get { return selectedTask; }
            set
            {
                if (value != selectedTask)
                {
                    selectedTask = value;
                    OnPropertyChanged();
                }
            }
        }

        private DetectionTaskDtoBase selectedTask;

        private async Task LoadTaskDataAsync()
        {
            try
            {
                if (selectedProcessIndex < 0 || selectedProcessIndex >= _tasks.Count)
                {
                    _logger.LogWarning("无效的索引: {Index}", selectedProcessIndex);
                    return;
                }

                var radarType = _configService.GetRadarType();
                var appService = _appServiceFactory.GetAppService(radarType);
                
                var startTime = _tasks[selectedProcessIndex].DetectMode.ToLower().Equals("dbs") 
                    ? DateTime.Now.Date 
                    : DateTime.MinValue;
                var endTime = _tasks[selectedProcessIndex].DetectMode.ToLower().Equals("dbs") 
                    ? DateTime.Now 
                    : DateTime.MaxValue;

                SelectedTask= await appService.GetTaskDataByTaskIdAsync(
                    _tasks[selectedProcessIndex].ProcessId,
                    startTime,
                    endTime,true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载任务数据失败: {Index}", selectedProcessIndex);
            }
        }

        [RelayCommand]
        private async Task LoadData()
        {
            try
            {
                var radarType = _configService.GetRadarType();
                var appService = _appServiceFactory.GetAppService(radarType);
                if (appService is IWindyDetectionTaskAppService)
                {
                    var result = await (appService as IWindyDetectionTaskAppService).GetDeviceStatusList(DateTime.MinValue, DateTime.MaxValue);
                }

                //_tasks.Clear();
                //foreach (var item in result.Items)
                //{
                //    _tasks.Add(item as DetectionTaskDtoBase);
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新任务列表失败");
            }
        }
    }
}
