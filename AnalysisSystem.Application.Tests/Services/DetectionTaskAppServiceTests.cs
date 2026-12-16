using Abp.Application.Services.Dto;
using AlgorithmEx;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Application.Tests.Utilities;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.EventBus.Local;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services
{
    /// <summary>
    /// DetectionTaskAppService.AnalysisAndSaveFilesAsync 单元测试
    /// 验证多文件分组、算法解析、持久化的核心逻辑
    /// </summary>
    public class DetectionTaskAppServiceTests : IDisposable
    {
        private readonly Mock<IDetectionTaskRepository<DetectionTask>> _repositoryMock;
        private readonly Mock<IAlgorithmService<DetectionTask>> _algorithmMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<ILocalEventBus> _eventBusMock;
        private readonly Mock<ILogger<DetectionTaskAppService>> _loggerMock;
        private readonly Mock<IServiceProvider> _serviceProviderMock;
        private readonly DetectionTaskAppService _service;

        public DetectionTaskAppServiceTests()
        {
            _repositoryMock = new Mock<IDetectionTaskRepository<DetectionTask>>();
            _algorithmMock = new Mock<IAlgorithmService<DetectionTask>>();
            _mapperMock = new Mock<IMapper>();
            _eventBusMock = new Mock<ILocalEventBus>();
            _loggerMock = MockHelpers.CreateLoggerMock<DetectionTaskAppService>();
            _serviceProviderMock = new Mock<IServiceProvider>();

            _service = new DetectionTaskAppService(
                _repositoryMock.Object,
                _algorithmMock.Object,
                _serviceProviderMock.Object,
                _eventBusMock.Object,
                _loggerMock.Object,
                _mapperMock.Object);
        }

        public void Dispose()
        {
            // Mock 不需要清理
        }

        /// <summary>
        /// 创建测试用 DetectionTask
        /// </summary>
        private DetectionTask CreateDetectionTask(string processId = "task-001")
        {
            return new DetectionTask(
                processId: processId,
                detectMode: "PPI",
                fullAngle: 360,
                startTime: new DateTime(2025, 12, 9, 10, 0, 0),
                endTime: new DateTime(2025, 12, 9, 10, 30, 0));
        }

        /// <summary>
        /// 配置 Mock：让 AnalyzeFilesAsync 返回指定 task
        /// </summary>
        private void SetupAlgorithmSuccess(DetectionTask task)
        {
            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ReturnsAsync(task);

            _repositoryMock
                .Setup(x => x.InsertAsync(It.IsAny<DetectionTask>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mapperMock
                .Setup(x => x.Map<DetectionTaskDto>(It.IsAny<DetectionTask>()))
                .Returns((DetectionTask t) => new DetectionTaskDto
                {
                    ProcessId = t.ProcessId,
                    DetectMode = t.DetectMode,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime
                });
        }

        #region 正常路径测试

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_SingleFile_ShouldCallAlgorithmOnce()
        {
            // Arrange
            var files = new List<string> { @"D:\LidarData\data_B_P_20251209_100000_001.dat" };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1, "单个文件应生成 1 个任务");
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()),
                Times.Once,
                "应调用 1 次算法");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_MultipleFilesInSameDir_ShouldGroupAsOneTask()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\LidarData\data_B_P_20251209_100000_001.dat",
                @"D:\LidarData\data_B_P_20251209_100500_002.dat",
                @"D:\LidarData\data_B_P_20251209_101000_003.dat"
            };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1, "同目录的多个文件应分组为 1 个任务");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_FilesInDifferentDirs_ShouldCreateMultipleTasks()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\LidarData\Day1\data_B_P_20251209_100000_001.dat",
                @"D:\LidarData\Day2\data_B_P_20251210_100000_001.dat"
            };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Items.Should().HaveCount(2, "不同目录应分别生成 2 个任务");
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()),
                Times.Exactly(2),
                "算法应被调用 2 次（每个目录一次）");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_EmptyFileList_ShouldReturnEmptyResult()
        {
            // Arrange
            var files = new List<string>();

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeEmpty("空文件列表应返回空结果");
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()),
                Times.Never,
                "空列表不应调用算法");
        }

        #endregion

        #region 持久化验证

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_Success_ShouldCallRepositoryInsert()
        {
            // Arrange
            var files = new List<string> { @"D:\LidarData\data.dat" };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            _repositoryMock.Verify(
                x => x.InsertAsync(It.IsAny<DetectionTask>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()),
                Times.Once,
                "应调用 Repository.InsertAsync 持久化任务");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_Success_ShouldMapToDto()
        {
            // Arrange
            var files = new List<string> { @"D:\LidarData\data.dat" };
            var task = CreateDetectionTask("task-123");
            SetupAlgorithmSuccess(task);

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            _mapperMock.Verify(
                x => x.Map<DetectionTaskDto>(It.IsAny<DetectionTask>()),
                Times.Once,
                "应调用 Mapper.Map<DetectionTaskDto> 转换");
            result.Items[0].ProcessId.Should().Be("task-123");
        }

        #endregion

        #region 异常处理测试

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_AlgorithmThrows_ShouldCatchAndContinue()
        {
            // Arrange - 算法在第一个目录抛异常
            var files = new List<string>
            {
                @"D:\Dir1\data1.dat",
                @"D:\Dir2\data2.dat"
            };

            var task = CreateDetectionTask("task-dir2");
            var callCount = 0;

            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ReturnsAsync(() =>
                {
                    callCount++;
                    if (callCount == 1)
                        throw new InvalidOperationException("算法解析失败");
                    return task;
                });

            _repositoryMock
                .Setup(x => x.InsertAsync(It.IsAny<DetectionTask>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            _mapperMock
                .Setup(x => x.Map<DetectionTaskDto>(It.IsAny<DetectionTask>()))
                .Returns((DetectionTask t) => new DetectionTaskDto { ProcessId = t.ProcessId });

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().NotBeNull();
            // 一个目录失败应不影响另一个目录
            result.Items.Count.Should().Be(1, "第一个目录失败后，第二个目录应继续处理");
            result.Items[0].ProcessId.Should().Be("task-dir2");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_RepositoryThrows_ShouldCatchAndContinue()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\Dir1\data1.dat",
                @"D:\Dir2\data2.dat"
            };

            var task = CreateDetectionTask();
            var insertCount = 0;

            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ReturnsAsync(task);

            _repositoryMock
                .Setup(x => x.InsertAsync(It.IsAny<DetectionTask>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    insertCount++;
                    if (insertCount == 1)
                        throw new Exception("DB 写入失败");
                    return task;
                });

            _mapperMock
                .Setup(x => x.Map<DetectionTaskDto>(It.IsAny<DetectionTask>()))
                .Returns((DetectionTask t) => new DetectionTaskDto { ProcessId = t.ProcessId });

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Items.Count.Should().Be(1, "第一个目录的 Repository 失败后，第二个应继续");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_AllGroupsFail_ShouldReturnEmptyResult()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\Dir1\data1.dat",
                @"D:\Dir2\data2.dat"
            };

            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ThrowsAsync(new InvalidOperationException("完全失败"));

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().BeEmpty("所有目录失败时返回空结果，不抛异常");
        }

        #endregion

        #region 分组逻辑验证

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_GroupByParentDir_ShouldNotMixFiles()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\LidarData\2025-12-09\data1.dat",
                @"D:\LidarData\2025-12-09\data2.dat",
                @"D:\LidarData\2025-12-10\data3.dat",
                @"D:\LidarData\2025-12-10\data4.dat"
            };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            await _service.AnalysisAndSaveFilesAsync(files);

            // Assert - 验证 2 次调用，且文件被正确分组
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.Is<List<string>>(
                    list => list.Count == 2 && list.All(f => f.Contains("2025-12-09")))),
                Times.Once,
                "12-09 目录的 2 个文件应被一起传给算法");

            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.Is<List<string>>(
                    list => list.Count == 2 && list.All(f => f.Contains("2025-12-10")))),
                Times.Once,
                "12-10 目录的 2 个文件应被一起传给算法");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_DifferentDirectories_ShouldGroupSeparately()
        {
            // Arrange
            var files = new List<string>
            {
                @"C:\RadarA\data1.dat",
                @"D:\RadarB\data2.dat",
                @"E:\RadarC\data3.dat"
            };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()),
                Times.Exactly(3),
                "3 个不同目录应调用算法 3 次");
        }

        #endregion

        #region 返回类型验证

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_ShouldReturnListResultDto()
        {
            // Arrange
            var files = new List<string> { @"D:\data.dat" };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Should().BeOfType<ListResultDto<DetectionTaskDtoBase>>(
                "应返回 ListResultDto<DetectionTaskDtoBase> 类型");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_DtoItems_ShouldContainMappedTasks()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\Dir1\data1.dat",
                @"D:\Dir2\data2.dat"
            };
            var task1 = CreateDetectionTask("task-A");
            var task2 = CreateDetectionTask("task-B");

            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ReturnsAsync(() => task1)   // 默认返回 task1
                .Callback<List<string>>(files =>
                {
                    // 根据目录动态返回
                });

            // 使用 Sequence 实现不同目录不同返回
            var sequence = new Queue<DetectionTask>();
            sequence.Enqueue(task1);
            sequence.Enqueue(task2);

            _algorithmMock
                .Setup(x => x.AnalyzeFilesAsync(It.IsAny<List<string>>()))
                .ReturnsAsync(() => sequence.Count > 0 ? sequence.Dequeue() : task1);

            _repositoryMock
                .Setup(x => x.InsertAsync(It.IsAny<DetectionTask>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((DetectionTask t, bool autoSave, CancellationToken ct) => t);

            _mapperMock
                .Setup(x => x.Map<DetectionTaskDto>(It.IsAny<DetectionTask>()))
                .Returns((DetectionTask t) => new DetectionTaskDto { ProcessId = t.ProcessId });

            // Act
            var result = await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            result.Items.Should().HaveCount(2);
            var processIds = result.Items.Select(i => i.ProcessId).ToList();
            processIds.Should().Contain("task-A");
            processIds.Should().Contain("task-B");
        }

        #endregion

        #region 边界值测试

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_NullFileList_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            // 当前实现: GroupBy(null) 会抛 ArgumentNullException
            // 这反映了真实业务行为 - 不应传入 null
            var act = () => _service.AnalysisAndSaveFilesAsync(null!);
            await act.Should().ThrowAsync<ArgumentNullException>(
                "GroupBy 在 null 输入时会抛 ArgumentNullException（保护性编程）");
        }

        [Fact]
        public async Task AnalysisAndSaveFilesAsync_SingleDirMultipleFiles_ShouldPassAllToAlgorithm()
        {
            // Arrange
            var files = new List<string>
            {
                @"D:\SameDir\file1.dat",
                @"D:\SameDir\file2.dat",
                @"D:\SameDir\file3.dat",
                @"D:\SameDir\file4.dat",
                @"D:\SameDir\file5.dat"
            };
            var task = CreateDetectionTask();
            SetupAlgorithmSuccess(task);

            // Act
            await _service.AnalysisAndSaveFilesAsync(files);

            // Assert
            _algorithmMock.Verify(
                x => x.AnalyzeFilesAsync(It.Is<List<string>>(list => list.Count == 5)),
                Times.Once,
                "5 个文件应在同一次算法调用中处理");
        }

        #endregion
    }
}