using AlgorithmEx;
using AlgorithmEx.Algorithm;
using AlgorithmEx.Model;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class WindyAerosolTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(12)]
    public void Dbs_checks_input_for_every_complete_four_radial_group(int radialCount)
    {
        var data = new ProductsData
        {
            ScanMode = SCAN_MODE.DBS,
            Range = new AlgorithmEx.Range { GateResolution = 30, Value = [30, 60, 90, 120] },
            RadialDataList = Enumerable.Range(0, radialCount)
                .Select(_ => new RadialData { SpectralData = [1d, 2d, 3d, 4d], CNR = [1d] }).ToList()
        };

        Assert.Throws<ArgumentException>(() => data.DataAnalsis());
    }

    [Fact]
    public void Rejects_truncated_radial_before_calling_native_code()
    {
        var data = new ProductsData
        {
            ScanMode = SCAN_MODE.PPI,
            Range = new AlgorithmEx.Range { GateResolution = 30, Value = [30, 60, 90, 120] },
            RadialDataList = [new RadialData { SpectralData = [1d, 2d, 3d, 4d], CNR = [1d] }]
        };

        Assert.Throws<ArgumentException>(() => data.DataAnalsis());
        Assert.Empty(data.RawResolutionProducts);
    }
}
