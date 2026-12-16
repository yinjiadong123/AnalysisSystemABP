using AnalysisSystem.ColorGraph.Series;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using FluentAssertions;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class PpiOverlayPresentationTests
{
    [Fact]
    public void CommonPpiWindGridShouldNotBeThinned()
    {
        WindBarbSeries.GetSamplingStep(360, 100).Should().Be(1);
    }

    [Fact]
    public void VeryLargePpiWindGridShouldStillBeThinnedToProtectRendering()
    {
        WindBarbSeries.GetSamplingStep(1000, 1000).Should().Be(5);
    }

    [Fact]
    public void PpiScanInfoShouldIncludeCurrentCycleParameters()
    {
        var info = AnalysisMainViewModel.FormatPpiScanInfo(
            new DateTime(2026, 11, 12, 9, 30, 0),
            new RadarDataAdapter.PpiScanMetadata(5, 2, 0, 360));

        info.Should().Contain("扫描参数").And.Contain("5.0°").And.Contain("2.0°")
            .And.Contain("2026-11-12 09:30:00");
    }

    [Fact]
    public void PpiMetadataShouldReadElevationStepAndAzimuthRangeFromRadials()
    {
        const string json = """
        {"RadialDataList":[
          {"RadialInfo":{"Elevation":5.0,"Azimuth":0.0,"AngularResolution":2.0}},
          {"RadialInfo":{"Elevation":5.0,"Azimuth":358.0,"AngularResolution":2.0}}
        ]}
        """;

        RadarDataAdapter.GetPpiScanMetadata(json).Should().Be(new RadarDataAdapter.PpiScanMetadata(5, 2, 0, 360));
    }
}
