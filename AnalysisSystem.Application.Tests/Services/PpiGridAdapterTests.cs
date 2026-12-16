using AnalysisSystem.Winform.Services;
using System.Text.Json;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class PpiGridAdapterTests
{
    [Fact]
    public void Legacy_flat_array_must_not_guess_a_square_and_drop_cells()
    {
        Assert.Null(RadarDataAdapter.ToPpiGrid2D(new object[] { 1d, 2d, 3d, 4d, 5d, 6d }));
    }

    [Fact]
    public void Grid_uses_explicit_rectangular_dimensions_and_keeps_xy_order()
    {
        // JSON round-trip mirrors object[] values received by HttpClient.
        var flat = JsonSerializer.Deserialize<object[]>("[1,2,3,4,5,6]");
        var grid = RadarDataAdapter.ToPpiGrid2D(flat, 2, 3);
        Assert.NotNull(grid);
        Assert.Equal(2, grid.GetLength(0));
        Assert.Equal(3, grid.GetLength(1));
        Assert.Equal(6d, grid[1, 2]);
        Assert.Equal(4d, grid[1, 0]);
    }

    [Fact]
    public void Infinity_is_not_a_valid_wind_cell()
    {
        Assert.Null(RadarDataAdapter.ToPpiGrid2D(new object[] { double.PositiveInfinity }));
    }
}
