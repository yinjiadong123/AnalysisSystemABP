using CommunityToolkit.Mvvm.ComponentModel;
using OxyPlot;
using OxyPlot.Axes;
using System;

namespace AvaloniaTest.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public string Greeting { get; } = "Welcome to Avalonia!";
        static double MaxHeight = 27000;
        static OxyColor[] oxyColor3 = new OxyColor[]
        {
            OxyColor.FromArgb(255,0,61,223),
            OxyColor.FromArgb(255,0,172,192),
            OxyColor.FromArgb(255,90,250,0),
            OxyColors.Yellow,
            OxyColors.Orange,
            OxyColors.Red
        };

        [ObservableProperty]
        private PlotModel heatModel;

        public MainWindowViewModel()
        {
            HeatModel = HeatMapSeries();
        }

        /// <summary>
        /// Creates a 'jet' palette with the specified number of colors.
        /// </summary>
        /// <param name="numberOfColors">The number of colors to create for the palette.</param>
        /// <returns>A palette.</returns>
        public static OxyPalette Jet(int numberOfColors = 200)
        {
            return OxyPalette.Interpolate(
                numberOfColors,
               oxyColor3);
        }

        public static PlotModel HeatMapSeries()
        {
            var model = new PlotModel
            {
                PlotType = PlotType.Polar,
                PlotAreaBorderThickness = new OxyThickness(0),
            };

            model.Axes.Add(new AngleAxis
            {
                StartAngle = 90,
                EndAngle = -270,
                Minimum = 0,
                Maximum = 360,
                MajorStep = 30,
                MinorStep = 30,
                Layer = AxisLayer.AboveSeries,
                FormatAsFractions = true,
                FractionUnitSymbol = "°",
                Angle = 180,
                IsAxisVisible = true,
            });

            model.Axes.Add(new MagnitudeAxis
            {
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.DashDashDot,
                MajorGridlineColor = OxyColors.Gray,
                MinorGridlineColor = OxyColors.Gray,
                MinorStep = 1000,
                Layer = AxisLayer.AboveSeries,
                Maximum = MaxHeight,
                Minimum = 0,
                FormatAsFractions = true,
                FractionUnitSymbol = "m",
            });

            model.Axes.Add(new LinearColorAxis
            {
                Position = AxisPosition.Right,
                Palette = Jet(200),
                HighColor = oxyColor3[oxyColor3.Length - 1],
                LowColor = oxyColor3[0],
                InvalidNumberColor = OxyColors.Transparent,
                Maximum = 10,
                Minimum = 0,
            });

            var vis = GenerateRandom2DIntArray(100, 100, 0, 10);
            model.Series.Add(new PolarHeatMapSeries
            {
                Data = vis,
                Angle0 = 0,
                Angle1 = 360,
                Magnitude0 = 0,
                Magnitude1 = MaxHeight,
                Interpolate = true,
                Background = OxyColors.Transparent,
            });

            return model;
        }

        /// <summary>
        /// 生成指定大小、指定范围的随机整数二维数组
        /// </summary>
        /// <param name="rows">行数</param>
        /// <param name="cols">列数</param>
        /// <param name="minValue">最小值（包含）</param>
        /// <param name="maxValue">最大值（不包含）</param>
        /// <returns>随机二维数组</returns>
        public static double[,] GenerateRandom2DIntArray(int rows, int cols, int minValue, int maxValue)
        {
            // 校验参数合法性
            if (rows <= 0 || cols <= 0)
                throw new ArgumentException("行数和列数必须大于0");
            if (minValue >= maxValue)
                throw new ArgumentException("最小值必须小于最大值");

            // 核心：创建 Random 实例（避免多次实例化导致随机数重复）
            Random random = new Random();
            double[,] array = new double[rows, cols];

            // 嵌套循环填充随机数
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i, j] = random.Next(minValue, maxValue);
                }
            }

            return array;
        }
    }
}
