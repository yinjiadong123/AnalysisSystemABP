using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.Entity
{
    /// <summary>
    /// 气象局文件名命名规则
    /// </summary>
    public class NamingRules
    {
		/// <summary>
		/// 国内交换文件
		/// Z
		/// </summary>
		public string pFlag { get; set; }

		/// <summary>
		/// 大气成分
		/// RADR 表示雷达资料；
		/// </summary>
		public string productidentifier { get; set; }

		/// <summary>
		/// 按台站区站号进行编码
		/// I
		/// </summary>
		public string of1ag { get; set; }

		/// <summary>
		/// 气象台站区站号，5位字符
		/// Iiiii
		/// </summary>
		public string originator { get; set; }

		/// <summary>
		/// 文件生成时间，14位数字，观测时间世界时（UTC）
		/// </summary>
		public string createTime { get; set; }

		/// <summary>
		/// 资料属性（必填——B:基数据  P:产品数据）
		/// </summary>
		public string ftype { get; set; }

		/// <summary>
		/// 设备标识
		/// CDWL 表示相干测风激光雷达资料；
		/// </summary>
		public string deviceidentification { get; set; }

		/// <summary>
		/// 扫描模式 【基数据有此字段】
		/// 平面位置显示（PPI），距离高度显示（RHI），多普勒光束定向摆动（DBS），体扫（VCP），扇扫（SS），自定义扫描方式（CS）
		/// </summary>
		public string scantype { get; set; }

		/// <summary>
		/// 雷达型号：远距离（LR）中距离（MR）近距离（CR）
		/// </summary>
		public string lidartype { get; set; }

		/// <summary>
		/// 产品号 见表 B.11 【产品数据有此字段】
		/// 载噪比 CNR   径向速度 V       谱宽 W      谱强 I       可信度 CL
		/// 010 PPI       020 PPI         030 PPI     040 PPI      050 PPI
		/// 011 RHI       021 RHI         031 RHI     041 RHI      051 RHI
		/// 012 THI       022 THI         032 THI     042 THI      052 THI
		/// 013 TRI       023 TRI         033 TRI     043 TRI      053 TRI
		/// 
		/// RWSH 060 PPI 径向 RADIAL PPI径向风切变 RWSH (Radial wind shear)
		///      061 RHI 径向 RADIAL RHI径向风切变 RWSH (Radial wind shear)
		/// AWSH 070 PPI 径向 RADIAL 方位风切变 AWSH (Azimuth wind shear)
		/// EWSH 080 RHI 径向 RADIAL 仰角风切变 EWSH (Elevation wind shear)
		/// HWS  092 --  栅格 RASTER 水平风速 HWS (Horizontal Wind Speed)
		/// HWD  093 --  栅格 RASTER 水平风向 HWD (Horizontal Wind Direction)
		/// VWS  094 --  栅格 RASTER 垂直风速 VWS (Vertical Wind Speed)
		/// ROBS 095 --  列表 TABLE  实时风廓线 ROBS (Real-time wind profile)
		/// MOBS 096 --  列表 TABLE  分钟级风廓线
		/// HOBS 097 --  列表 TABLE  半小时风廓线
		/// OOBS 098 --  列表 TABLE  一小时风廓线
		/// </summary>
		public string productnumber { get; set; }

		/// <summary>
		/// 文件类型必填(TXT：文本格式(二级产品)  BIN：二进制编码格式(原始文件和一级产品)  XML：XML格式文档(状态))
		/// </summary>
		public string type { get; set; }

	}
}
