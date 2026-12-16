/***********************************************************************************
*命名空间：AlgorithmEx
*文件名：ProductsInfo
*创建人：xiaoyun_liu
*创建时间：2023/12/8 9:48:34
*描述：
*
*====================================================================================
* 修改时间：2023/12/8 9:48:34
* 修改人：xiaoyun_liu
* 描述：
* 
**************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx
{
	public class ProductsInfo
	{
		

		public virtual int ValidGatesNum
		{
			get;
			set;
		}

		/// <summary>
		/// 水平风速
		/// </summary>
		public virtual object[] HorizontalSpeed
		{
			get;
			set;
		}

		/// <summary>
		/// 水平风向
		/// </summary>
		public virtual object[] HorizontalDirection
		{
			get;
			set;
		}

		/// <summary>
		/// 垂直风速
		/// </summary>
		public virtual object[] VerticalSpeed
		{
			get;
			set;
		}

		public virtual object[,] PPIArray
		{
			get;
			set;
		}

        /// <summary>PPI 栅格 X/Y 方向的物理分辨率（米）。矩阵索引为 [x,y]。</summary>
        public double PpiXResolution { get; set; }
        public double PpiYResolution { get; set; }

		/// <summary>
		/// 消光系数
		/// </summary>
		public virtual object[] EXT
		{
			get;
			set;
		}

		/// <summary>
		/// 后向散射系数
		/// </summary>
		public virtual object[] BCS
		{
			get;
			set;
		}


		/// <summary>
		///  湍流强度(无量纲)
		/// </summary>
		public virtual object[] TIntensity
		{
			get;
			set;
		}

		/// <summary>
		///  湍流动能消耗率
		/// </summary>
		public virtual object[] Turdis
		{
			get;
			set;
		}

		/// <summary>
		///  风切变强度(1/s)
		/// </summary>
		public virtual object[] WShear
		{
			get;
			set;
		}

		/// <summary>
		/// 风可信度（-1：无数据，0：数据不可信，1：数据可信）
		/// </summary>
		public virtual object[] WindCredibility
		{
			get;
			set;
		}

		/// <summary>
		/// 垂直气流可信度（-1：无数据，0：数据不可信，1：数据可信）
		/// </summary>
		public virtual object[] VACredibility
		{
			get;
			set;
		}

		/// <summary>
		/// 风速标准偏差
		/// </summary>
		public virtual object StandardDev
		{
			get;
			set;
		}

		/// <summary>
		/// 边界层
		/// </summary>
		public virtual object PBL
		{
			get;
			set;
		}
		/// <summary>
		/// 云底高
		/// </summary>
		public virtual object CloudBase
		{
			get;
			set;
		}

		/// <summary>
		/// 云顶高
		/// </summary>
		public virtual object CloudTop
		{
			get;
			set;
		}

		/// <summary>
		/// 能见度
		/// </summary>
		public virtual object[] Visibilities
		{
			get;
			set;
		}
		/// <summary>
		/// PM10
		/// </summary>
		public virtual object[] PM10
		{
			get;
			set;
		}
		/// <summary>
		/// PM25
		/// </summary>
		public virtual object[] PM25
		{
			get;
			set;
		}

	}
}
