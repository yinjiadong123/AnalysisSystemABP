using AlgorithmEx.OrigionalData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx
{
    public abstract class OriginalDataBase:IDisposable
    {
        public float Height//高度
        {
            get;
            set;
        }
        public DateTime Time//时间
        {
            get;
            set;
        }

        public string FileName//文件名
        {
            get;
            set;
        }


        public string SiteName//站点
        {
            get;
            set;
        }

        public DateTime StartDate//开始时间
        {
            get;
            set;
        }

        public DateTime EndDate//结束时间
        {
            get;
            set;
        }

        public int SeaLevel//海拔高度
        {
            get;
            set;
        }

        public float Longitude//经度
        {
            get;
            set;
        }

        public float Latitude//纬度
        {
            get;
            set;
        }

        public float Temperature//温度
        {
            get;
            set;
        }

        public float Pa//压强
        {
            get;
            set;
        }
        public float CompassAngle//电子罗盘角度
        {
            get;
            set;
        }
        public float HoriAngle//水平角
        {
            get;
            set;
        }
        public float VertAngle//垂直角
        {
            get;
            set;
        }
        public int LaserShots
        {
            get;
            set;
        }

        public int RepetitionRate
        {
            get;
            set;
        }

        public int LaserShots2
        {
            get;
            set;
        }

        public short DetectMode
        {
            get;
            set;
        }

        public int RepetitionRate2
        {
            get;
            set;
        }

        public int ColumnCount
        {
            get;
            set;
        }
        public long ProcessId
        {
            get;
            set;
        }
        protected int dataLength;//数据解析长度
        public ChannelType[] ChannelInfo { get; set; }
        public OriginalDataBase(string filename)
        {
            analysisOriginalData(filename);
        }
        public OriginalDataBase(string filename,int length)
        {
            dataLength = length;
            analysisOriginalData(filename);
        }
        public OriginalDataBase(string[] files)
        {
            for (int i = 0; i < files.Length; i++)
            {
                analysisOriginalData(files[i]);
            }
            
        }
        public abstract void analysisOriginalData(string filename);
        /// <summary>
        /// 16进制字符串转换成字节数组
        /// </summary>
        /// <param name="s">16进制字符串："323535"</param>
        /// <returns>字节数组：0x32 0x35 0x35</returns>
        protected byte[] FindAndRemoveByteArray(byte[] byteArray, byte[] findArray)
        {
            int byteLen = byteArray.Length;
            int finLen = findArray.Length;
            bool isFind;
            for (int i = 0; i < byteLen; i++)
            {
                isFind = true;
                for (int j = 0; j < finLen; j++)
                {
                    if (byteArray[i + j] != findArray[j])
                    {
                        isFind = false;
                        break;
                    }
                }
                if (isFind)
                {
                    int index = i + finLen;
                    byte[] rebyte = new byte[byteLen - index];
                    Array.Copy(byteArray, index, rebyte, 0, rebyte.Length);
                    return rebyte;
                }
            }
            return null;
        }

        public void Dispose()
        {
            
        }
    }
}
