using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace WindyDataStandardFormatLib.Tools
{
    /// <summary>
    /// 转换类
    /// </summary>
    public class ConvertHelper
    {
        /// <summary>
        /// int32转byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytesByInt32(int value)
        {
            byte[] byte4 = new byte[4];
            Union union = new Union()
            {
                DataInt = value
            };
            byte4[0] = union.Byte4;
            byte4[1] = union.Byte3;
            byte4[2] = union.Byte2;
            byte4[3] = union.Byte1;
            return byte4;
        }

        /// <summary>
        /// 字符串转byte[]
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public static byte[] GetBytesByString(string obj, int len)
        {
            byte[] numArray = new byte[len];
            byte[] bytes = Encoding.ASCII.GetBytes(obj);
            for (int i = 0; i < len; i++)
            {
                if (i < len - (int)bytes.Length)
                {
                    numArray[i] = 0;
                }
                else
                {
                    numArray[i] = bytes[i - (len - (int)bytes.Length)];
                }
            }
            var ss = Encoding.ASCII.GetString(numArray);
            return numArray;
        }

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
    }
}
