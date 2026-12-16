using AlgorithmEx.OrigionalData;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AlgorithmEx.Model
{

    public class OriginalDataO3_2 : OriginalDataBase
    {
        public OriginalDataO3_2(string filename) : base(filename)
        {

        }

        public OriginalDataO3_2(string filename, int length) : base(filename, length)
        {
        }

        public override void analysisOriginalData(string filename)
        {
            try
            {
                Regex reg = new Regex(@"\r\n");
                byte[] dataByte = File.ReadAllBytes(filename);
                string data = Encoding.ASCII.GetString(dataByte);
                int i = 0;
                string[] dataArray = reg.Split(data);
                ChannelType.Union union = new ChannelType.Union();

                //第一行（文件名）
                FileName = dataArray[i].Trim();
                //第二行
                string[] sysInfo = dataArray[++i].Trim().Split(' ');
                if (sysInfo[0].Contains("/"))
                {
                    List<string> strlist = sysInfo.ToList();
                    strlist.Insert(0, " ");
                    sysInfo = strlist.ToArray();
                }
                //站点名
                SiteName = sysInfo[0];
                //开始时间
                string[] strArray = sysInfo[1].Split('/');
                string st = String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[1], strArray[0], sysInfo[2]);

                StartDate = Convert.ToDateTime(String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[1], strArray[0], sysInfo[2]));

                Longitude = Convert.ToSingle(sysInfo[6].Length > 2 ? sysInfo[5].Substring(2) : "0");
                Latitude = Convert.ToSingle(sysInfo[7].Length > 2 ? sysInfo[6].Substring(2) : "0");

                CompassAngle = Convert.ToSingle(sysInfo[9]);
                HoriAngle = Convert.ToSingle(sysInfo[10]);
                VertAngle = Convert.ToSingle(sysInfo[11]);
                //  difertAngle = Convert.ToSingle(sysInfo[10]);
                dataByte = FindAndRemoveByteArray(dataByte, new byte[] { 13, 10, 13, 10 });

                //第三行
                string[] laserParm = dataArray[++i].Trim().Split(' ');
                //the number of laser shots of the Type 1 laser
                LaserShots = Convert.ToInt32(laserParm[0]);
                //the repetition rate of the Type 1 laser
                RepetitionRate = Convert.ToInt32(laserParm[1]);
                //the number of laser shots of the Type 2 laser
                ColumnCount = Convert.ToInt32(laserParm[4]);
                i++;
                int k = -2;
                //解析通道属性
                ChannelInfo = new ChannelType[ColumnCount];
                int count = 0;
                string[] channelInfo;
                string[] channelWave;
                ChannelType item;
                for (int j = 0; j < ColumnCount; j++)
                {
                    channelInfo = dataArray[j + i].Trim().Split(' ');
                    channelWave = channelInfo[7].Split('.');
                    item = ChannelInfo[j] = new ChannelType();
                    item.Active = Convert.ToInt32(channelInfo[0]);
                    item.NumPoints = Convert.ToInt32(channelInfo[3]);
                    item.SpatialResolution = Convert.ToSingle(channelInfo[6]);

                    item.WaveLength = channelWave[0];
                    if (channelWave.Length > 1)
                        item.WaveType = channelWave[1];
                    item.ADCNumBits = Convert.ToInt32(channelInfo[12]);
                    item.ShotsNum = Convert.ToSingle(channelInfo[13]);    
                    
                    //解析通道数据
                    k++;
                    count = (j + 1) * (item.NumPoints << 2) + (j << 1);
                    item.data = new List<long>();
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

            }
            catch
            {
                return;
            }
        }

    }
}
