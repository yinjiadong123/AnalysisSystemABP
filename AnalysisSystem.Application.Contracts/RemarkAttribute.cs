// <copyright file="RemarkAttribute.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

/***********************************************************************************
*命名空间：Windy.Business.Entity
*文件名：RemarkAttribute
*创建人：xiaoyun_liu
*创建时间：2023/7/7 10:29:52
*描述：
*
*====================================================================================
* 修改时间：2023/7/7 10:29:52
* 修改人：xiaoyun_liu
* 描述：
**************************************************************************************/
using System;
using System.Reflection;

namespace AnalysisSystem.Application.Contracts
{
	/// <summary>
	/// 备注特性
	/// </summary>
	public class RemarkAttribute : Attribute
    {
		/// <summary>
		/// Initializes a new instance of the <see cref="RemarkAttribute"/> class.
		/// </summary>
		/// <param name="remark">备注</param>
		public RemarkAttribute(string remark)
        {
            this.Remark = remark;
        }

		/// <summary>
		/// Gets or sets 备注
		/// </summary>
		public string Remark { get; set; }

		/// <summary>
		/// 获取枚举的备注信息
		/// </summary>
		/// <param name="val">枚举值</param>
		/// <returns>备注</returns>
		public static string GetEnumRemark(Enum val)
        {
            Type type = val.GetType();
            FieldInfo fd = type.GetField(val.ToString());
            if (fd == null)
			{
				return string.Empty;
			}

			object[] attrs = fd.GetCustomAttributes(typeof(RemarkAttribute), false);
            string name = string.Empty;
            foreach (RemarkAttribute attr in attrs)
            {
                name = attr.Remark;
            }

            return name;
        }

        /// <summary>
        /// 获取备注
        /// </summary>
        /// <param name="item">属性</param>
        /// <returns>备注</returns>
        public static string GetReMark(PropertyInfo item)
        {
            object[] attrs = item.GetCustomAttributes(typeof(RemarkAttribute), false);
            if (attrs == null)
            {
                return string.Empty;
            }

            string name = string.Empty;
            foreach (RemarkAttribute attr in attrs)
            {
                name = attr.Remark;
            }

            return name;
        }
    }
}
