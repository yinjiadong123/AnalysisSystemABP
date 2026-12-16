using System;
using System.Threading;
using System.Threading.Tasks;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using Moq;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;
public class SettingsIntegrationTests
{
    [Fact]
    public async Task Loads_and_saves_paths_without_changing_other_settings()
    {
        var original = new FilePathSettingsDto { RawDataDirectory = "/old", RawDataBackupDirectory = "/backup", IsStartup = true, IntervalTime = 60, FileType = "*.BIN", RadarType = "Windy" };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetFilePathSettingsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(original);
        api.Setup(x => x.UpdateFilePathSettingsAsync(It.IsAny<FilePathSettingsDto>(), It.IsAny<CancellationToken>())).ReturnsAsync((FilePathSettingsDto dto, CancellationToken _) => dto);
        var model = new AnalysisMainViewModel(api.Object);
        var load = typeof(AnalysisMainViewModel).GetMethod("LoadFileSettingsAsync");
        var save = typeof(AnalysisMainViewModel).GetMethod("SaveFileSettingsAsync");
        Assert.NotNull(load); Assert.NotNull(save);
        await (Task)load!.Invoke(model, null)!;
        Assert.Equal("/old", model.DataSource);
        await (Task)save!.Invoke(model, ["/new", "/newbackup"])!;
        Assert.Equal("/new", model.DataSource);
        api.Verify(x => x.UpdateFilePathSettingsAsync(It.Is<FilePathSettingsDto>(s => s.RawDataDirectory == "/new" && s.RawDataBackupDirectory == "/newbackup" && s.IsStartup && s.IntervalTime == 60 && s.FileType == "*.BIN"), It.IsAny<CancellationToken>()), Times.Once);
    }
}
