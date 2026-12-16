/***********************************************************************************
*命名空间：CASP.Tools
*文件名：ZipHelper
*创建人：xiaoyun_liu
*创建时间：2023/4/24 15:43:27
*描述：
*
*====================================================================================
* 修改时间：2023/4/24 15:43:27
* 修改人：xiaoyun_liu
* 描述：
* 
**************************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace AnalysisSystem.Application.Tools
{
    /// <summary>
    /// GZIP使用帮助类
    /// </summary>
    public class ZipHelper
    {
        /// <summary>
        /// GZIP压缩
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string GZipCompress(string str)
        {
            byte[] rawData = System.Text.Encoding.UTF8.GetBytes(str);

            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream compressedzipStream = new GZipStream(ms, CompressionMode.Compress, true))
                {
                    compressedzipStream.Write(rawData, 0, rawData.Length);
                    compressedzipStream.Close();
                    byte[] temp = ms.ToArray();
                    return Convert.ToBase64String(temp);
                }
            }
        }

        /// <summary>
        /// GZIP解压字符串
        /// </summary>
        /// <param name="zipString"></param>
        /// <returns></returns>
        public static string GZipDecompress(string zipString)
        {
            byte[] rawData = Convert.FromBase64String(zipString);
            using (MemoryStream tempMs = new MemoryStream())
            {
                using (MemoryStream ms = new MemoryStream(rawData))
                {
                    GZipStream Decompress = new GZipStream(ms, CompressionMode.Decompress);

                    Decompress.CopyTo(tempMs);

                    Decompress.Close();

                    return System.Text.Encoding.UTF8.GetString(tempMs.ToArray());
                }
            }
        }
    }
}
