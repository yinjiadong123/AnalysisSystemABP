/***********************************************************************************
*命名空间：CASP.Tools
*文件名：XmlHelper
*创建人：xiaoyun_liu
*创建时间：2023/4/24 15:41:38
*描述：
*
*====================================================================================
* 修改时间：2023/4/24 15:41:38
* 修改人：xiaoyun_liu
* 描述：
* 
**************************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace AnalysisSystem.Application.Tools
{
    /// <summary>
    /// Xml使用帮助类
    /// </summary>
    public class XmlHelper
    {
        /// <summary>
        /// xml序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static string XMLSerialize<T>(T entity)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.UTF8;
            settings.Indent = true;
            MemoryStream mem = new MemoryStream();
            using (XmlWriter writer = XmlWriter.Create(mem, settings))
            {
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
                xmlSerializer.Serialize(writer, entity, ns);
            }
            return Encoding.UTF8.GetString(mem.ToArray());
        }

        /// <summary>
        /// xml反序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlStr"></param>
        /// <returns></returns>
        public static T XMLDeserialize<T>(string xmlStr)
        {
            string temp = Regex.Replace(xmlStr, "^[^<]", "");
            using (StringReader sr = new StringReader(temp))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                var result = (T)serializer.Deserialize(sr);
                return result;
            }
        }
    }
}
