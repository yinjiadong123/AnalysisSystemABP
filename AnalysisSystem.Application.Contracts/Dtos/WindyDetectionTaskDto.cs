using System;
using System.Collections.Generic;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    public class WindyDetectionTaskDto : DetectionTaskDtoBase
    {
        
        public float StartAngle { get; set; }
        public float EndAngle { get; set; }
        public float StepAngle { get; set; }
        public string Remark { get; set; }
        public List<WindyRawDataDto> WindyRawDatas { get; set; }

        public  object[] HorizontalSpeed { get; set; }

        public object[] HorizontalDirection { get; set; }

        /// <summary>PPI 栅格元数据。HorizontalSpeed/Direction 使用 x*sizeY+y 展平；DBS 保持原廓线语义。</summary>
        public int PpiGridSizeX { get; set; }
        public int PpiGridSizeY { get; set; }
        public double PpiGridXResolution { get; set; }
        public double PpiGridYResolution { get; set; }
        public DateTime? PpiScanTime { get; set; }

        /// <summary>
        /// 抽稀后的水平风速时间序列（时间 → 高度廓线），供前端垂直伪彩图。
        /// 廓线长度 = 高度档数，与 HeightLevels 一一对应。
        /// </summary>
        public Dictionary<DateTime, object[]> HorizontalSpeedSeries { get; set; }

        /// <summary>
        /// 抽稀后的水平风向时间序列（时间 → 高度廓线），供前端垂直伪彩图。
        /// </summary>
        public Dictionary<DateTime, object[]> HorizontalDirectionSeries { get; set; }

        /// <summary>
        /// 垂直伪彩图的高度轴（米），与廓线索引一一对应。
        /// </summary>
        public object[] HeightLevels { get; set; }

        /// <summary>气溶胶反演使用的基数据距离轴（米）；不使用风廓线产品的高度轴。</summary>
        public object[]? AerosolHeightLevels { get; set; }
        public Dictionary<DateTime, object[]> ExtinctionSeries { get; set; } = new();
        public Dictionary<DateTime, object[]> BackscatterSeries { get; set; } = new();
        public Dictionary<DateTime, object[]> Pm10Series { get; set; } = new();
        public Dictionary<DateTime, object[]> Pm25Series { get; set; } = new();
        public Dictionary<DateTime, object[]> VisibilitySeries { get; set; } = new();
        public string? AerosolCalculationWarning { get; set; }

        public Dictionary<DateTime, object[]> VerticalSpeed { get; set; }

        public Dictionary<DateTime, object[]> SpectralData { get; set; }
        public Dictionary<DateTime, object[]> RadialSpeed { get; set; }
        public Dictionary<DateTime, object[]> CNR { get; set; }
        public Dictionary<DateTime, object[]> Bandwidth { get; set; }

        public Dictionary<DateTime, object[]> HWind_Intensity { get; set; }
        public Dictionary<DateTime, object[]> HWind_Shear { get; set; }
        /// <summary>风切变及湍流算法不可用时的说明；不影响其他数据产品。</summary>
        public string? WindCalculationWarning { get; set; }

        public Dictionary<DateTime, object> H_Angles { get; set; }

        public Dictionary<DateTime, object> V_Angles { get; set; }

        public WindyDetectionTaskDto()
        {
            WindyRawDatas = new List<WindyRawDataDto>();
            HorizontalSpeedSeries = new Dictionary<DateTime, object[]>();
            HorizontalDirectionSeries = new Dictionary<DateTime, object[]>();
            VerticalSpeed = new Dictionary<DateTime, object[]>();
            SpectralData = new Dictionary<DateTime, object[]>();
            RadialSpeed = new Dictionary<DateTime, object[]>();
            CNR = new Dictionary<DateTime, object[]>();
            Bandwidth = new Dictionary<DateTime, object[]>();
            HWind_Intensity = new Dictionary<DateTime, object[]>();
            HWind_Shear = new Dictionary<DateTime, object[]>();
            H_Angles = new Dictionary<DateTime, object>();
            V_Angles = new Dictionary<DateTime, object>();
        }
    }
}
