using AlgorithmEx;
using AlgorithmEx.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindyDataStandardFormatLib.DataConfiguration;

namespace WindyDataStandardFormatLib
{
    interface IDataFormat
    {

        ProductsData Read(string file, out bool result);

        List<ProductsData> ReadList(string file,int duration);
        /// <summary>
        /// 写基数据
        /// </summary>
        /// <param name="windyData">雷达基本信息及信号数据</param>
        /// <param name="saveFilePath">文件存储路径</param>
        /// <returns>返回生成的文件名</returns>
        string DeviceWriteL0(WindyData windyData, string saveFilePath, Object fileName);

        /// <summary>
        /// 写产品数据
        /// </summary>
        /// <param name="windyData">雷达基本信息及信号数据</param>
        /// <param name="saveFilePath"></param>
        /// <returns>返回生成的文件名</returns>
        string DeviceWriteL1(WindyData windyData, string saveFilePath, Object fileName);

        /// <summary>
        /// 写状态文件
        /// </summary>
        /// <param name="status"></param>
        /// <param name="saveFilePath"></param>
        /// <param name="fileName"></param>
        Boolean DeviceWriteStatusXML(Status status, string saveFilePath, object fileName);
    }
}
