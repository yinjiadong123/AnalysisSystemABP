using AlgorithmEx.OrigionalData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AlgorithmEx.Model
{
    public class OriginalDataHPL
    {
        internal List<ushort> list_wave_length;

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


        /// <summary>
        /// PColor数据已经存在
        /// </summary>
        public bool IsPcolorDataExist { get; set; }

        /// <summary>
        /// Pgraph数据已经存在
        /// </summary>
        public bool IsPgraphDataExist { get; set; }

        public ChannelType4[] ChannelInfo { get; set; }



        public OriginalDataHPL(string path, Dictionary<DateTime, object> dt1 = null, Dictionary<DateTime, object> dt2 = null)
        {
            analysisOriginalData(path, dt1, dt2);
        }

        public void analysisOriginalData(string path, Dictionary<DateTime, object> dt1, Dictionary<DateTime, object> dt2)
        {
            IsPcolorDataExist = false;
            IsPgraphDataExist = false;
            Regex reg = new Regex(@"\r\n");
            byte[] dataByte = File.ReadAllBytes(path);
            string data = Encoding.ASCII.GetString(dataByte);
            int i = 0;
            string[] dataArray = reg.Split(data);
            ChannelType4.Union union = new ChannelType4.Union();
            //第一行（文件名）
            FileName = dataArray[i].Trim();
            //第二行
            string[] sysInfo = dataArray[++i].Trim().Split(' ');
            if (sysInfo.Length == 11)
            {
                List<string> strlist = sysInfo.ToList();
                strlist.Insert(0, " ");
                sysInfo = strlist.ToArray();
            }
            //站点名
            SiteName = sysInfo[0];
            //开始时间
            string[] strArray = sysInfo[1].Split('/');
            StartDate = Convert.ToDateTime(String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[1], strArray[0], sysInfo[2]));
            //StartDate = DateTime.ParseExact(string.Format("{0} {1}", sysInfo[1], sysInfo[2]), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
            if (dt1 != null && dt2 != null)
            {
                IsPcolorDataExist = dt1.ContainsKey(StartDate);
                IsPgraphDataExist = dt2.ContainsKey(StartDate);
            }
            if (IsPcolorDataExist && IsPgraphDataExist)
            {
                return;
            }
            dataByte = FindAndRemoveByteArray(dataByte, new byte[] { 13, 10, 13, 10 });
            //结束时间
            strArray = sysInfo[3].Split('/');
            EndDate = Convert.ToDateTime(String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[1], strArray[0], sysInfo[4]));
            //EndDate = DateTime.ParseExact(string.Format("{0} {1}", sysInfo[3], sysInfo[4]), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
            //海拔高度
            SeaLevel = Convert.ToInt32(sysInfo[5]);
            //经度
            Longitude = Convert.ToSingle(sysInfo[6]);
            //纬度
            Latitude = Convert.ToSingle(sysInfo[7]);
            //温度
            Temperature = Convert.ToSingle(sysInfo[10]);
            //压力
            Pa = Convert.ToSingle(sysInfo[11]);
            //第三行
            string[] laserParm = dataArray[++i].Trim().Split(' ');
            //the number of laser shots of the Type 1 laser
            LaserShots = Convert.ToInt32(laserParm[0]);
            //the repetition rate of the Type 1 laser
            RepetitionRate = Convert.ToInt32(laserParm[1]);
            //the number of laser shots of the Type 2 laser
            LaserShots2 = Convert.ToInt32(laserParm[2]);
            //the repetition rate of the Type 2 laser
            RepetitionRate2 = Convert.ToInt32(laserParm[3]);
            //数据列
            ColumnCount = Convert.ToInt32(laserParm[4]);
            i++;
            int k = -2;
            //解析通道属性
            ChannelInfo = new ChannelType4[ColumnCount];
            int count = 0;
            string[] channelInfo;
            string[] channelWave;
            ChannelType4 item;
            for (int j = 0; j < ColumnCount; j++)
            {

                channelInfo = dataArray[j + i].Trim().Split(' ');
                channelWave = channelInfo[7].Split('.');
                item = ChannelInfo[j] = new ChannelType4();
                item.Active = Convert.ToInt32(channelInfo[0]);
                item.PIA = Convert.ToInt32(channelInfo[1]);
                item.LaserType = Convert.ToInt32(channelInfo[2]);
                item.NumPoints = Convert.ToInt32(channelInfo[3]);
                item.Num1 = Convert.ToInt32(channelInfo[4]);
                item.HPM = Convert.ToInt32(channelInfo[5]);

                item.SpatialResolution = Convert.ToSingle(channelInfo[6]) / 1000;

                Int32.TryParse(channelWave[0], out item.WaveLength);
                item.WaveType = channelWave[1];
                item.ADCNumBits = Convert.ToInt32(channelInfo[12]);
                item.ShotsNum = Convert.ToSingle(channelInfo[13]);
                item.ADCDLDR = Convert.ToSingle(channelInfo[14]);
                item.Identifier = channelInfo[15];
                //解析通道数据
                k++;
                count = (j + 1) * (item.NumPoints << 2) + (j << 1);
                item.data = new List<float>();
                //int kk = 1;
                do
                {
                    union.Byte4 = dataByte[++k];
                    union.Byte3 = dataByte[++k];
                    union.Byte2 = dataByte[++k];
                    union.Byte1 = dataByte[++k];
                    //item.data.Add(union.DataInt / item.ShotsNum);
                    //if (kk == 1)
                    //{
                    item.data.Add(union.DataInt);
                    //    kk = -kk;
                    //}
                    //else
                    //{
                    //    kk = -kk;
                    //}
                    if (item.data.Count > 2000)
                    {
                        k = count;
                        break;
                    }
                    if (k >= count)
                    {
                        break;
                    }
                }
                while (k < dataByte.Length - 3);
            }
            //Stopwatch sw = new Stopwatch();
            //sw.Start();

            //sw.Stop();
            //Console.WriteLine(sw.ElapsedMilliseconds);
        }

        /// <summary>
        /// 16进制字符串转换成字节数组
        /// </summary>
        /// <param name="s">16进制字符串："323535"</param>
        /// <returns>字节数组：0x32 0x35 0x35</returns>
        private byte[] FindAndRemoveByteArray(byte[] byteArray, byte[] findArray)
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
    }
}
