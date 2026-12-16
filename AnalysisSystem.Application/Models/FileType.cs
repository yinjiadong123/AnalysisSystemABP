// <copyright file="FileType.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

/***********************************************************************************
*命名空间：VSQSAnalysisServer.Analysis
*文件名：FileType
*创建人：xiaoyun_liu
*创建时间：2023/6/28 15:08:56
*描述：
*
*====================================================================================
* 修改时间：2023/6/28 15:08:56
* 修改人：xiaoyun_liu
* 描述：
**************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Models
{
	/// <summary>
	/// 文件类型
	/// </summary>
	public enum FileType
	{
		_B_,
		_P_,
		STA,
		ALARM,
		XLSX,
		TXT
	}
}
