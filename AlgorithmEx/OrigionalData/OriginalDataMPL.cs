using AlgorithmEx.OrigionalData;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AlgorithmEx.Model
{
    public class OriginalDataMPL : OriginalDataBase
    {
        public OriginalDataMPL(string filename) : base(filename)
        {

        }

        public OriginalDataMPL(string filename,int length) : base(filename,length)
        {
        }

        
        public float addnum
        {
            get;
            set;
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
                string st = String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[0], strArray[1], sysInfo[2]);
                StartDate = Convert.ToDateTime(String.Format("{0}-{1}-{2} {3}", strArray[2], strArray[0], strArray[1], sysInfo[2]));
                //StartDate = DateTime.ParseExact(string.Format("{0} {1}", sysInfo[1], sysInfo[2]), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);

                //SCAN_MODE mode;
                //if (path.IndexOf("V_SCAN") >= 0)
                //{
                //    mode = SCAN_MODE.V_SCAN;
                //    HoriAngle = Convert.ToSingle(sysInfo[12]);
                //}
                //else if (path.IndexOf("H_SCAN") >= 0)
                //{
                //    mode = SCAN_MODE.H_SCAN;
                //    HoriAngle = Convert.ToSingle(sysInfo[11]);
                //}
                //else if (path.IndexOf("T_STILL") >= 0)
                //{
                //    mode = SCAN_MODE.T_STILL;
                //    HoriAngle = Convert.ToSingle(sysInfo[11]);
                //    VertAngle = Convert.ToSingle(sysInfo[12]);
                //}
                //else if (path.IndexOf("V_STILL") >= 0)
                //{
                //    mode = SCAN_MODE.V_STILL;
                //    HoriAngle = Convert.ToSingle(sysInfo[11]);
                //    VertAngle = Convert.ToSingle(sysInfo[12]);
                //}
                //if (IsPcolorDataExist && IsPgraphDataExist)
                //{
                //    return;
                //}

                Longitude = Convert.ToSingle(sysInfo[5].Length > 2 ? sysInfo[5].Substring(2) : "0");
                Latitude = Convert.ToSingle(sysInfo[6].Length > 2 ? sysInfo[6].Substring(2) : "0");
                //if (Longitude < Latitude)
                //{
                //    float temp = Longitude;
                //    Longitude = Latitude;
                //    Latitude = temp;
                //}
                CompassAngle = Convert.ToSingle(sysInfo[10]);
                HoriAngle = Convert.ToSingle(sysInfo[11]);
                VertAngle = Convert.ToSingle(sysInfo[12]);
                //  difertAngle = Convert.ToSingle(sysInfo[10]);
                dataByte = FindAndRemoveByteArray(dataByte, new byte[] { 13, 10, 13, 10 });

                //第三行
                string[] laserParm = dataArray[++i].Trim().Split(' ');
                //the number of laser shots of the Type 1 laser
                LaserShots = Convert.ToInt32(laserParm[0]);
                //the repetition rate of the Type 1 laser
                RepetitionRate = Convert.ToInt32(laserParm[1]);
                //the number of laser shots of the Type 2 laser
                ColumnCount = 4;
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
                    channelWave = channelInfo[3].Split('.');
                    item = ChannelInfo[j] = new ChannelType();
                    item.Active = Convert.ToInt32(channelInfo[0]);
                    item.NumPoints = Convert.ToInt32(channelInfo[1]);
                    item.SpatialResolution = Convert.ToSingle(channelInfo[2]);
                    item.WaveLength =channelWave[0];
                    if(channelWave.Length>1)
                        item.WaveType = channelWave[1];
                    item.ADCNumBits = Convert.ToInt32(channelInfo[4]);

                    item.ShotsNum = Convert.ToSingle(channelInfo[5]);
                    addnum = item.ShotsNum;
                    item.data = new List<Int64>();
                }
                //解析通道数据
                k++;
                //count = (j + 1) * (item.NumPoints << 2) + (j << 1);
                dataLength = dataLength == 0 ? dataByte.Length / 32 : dataLength;
                for (int l = 0; l < dataLength; l++)
                {
                    union.Byte8 = dataByte[++k];
                    union.Byte7 = dataByte[++k];
                    union.Byte6 = dataByte[++k];
                    union.Byte5 = dataByte[++k];
                    union.Byte4 = dataByte[++k];
                    union.Byte3 = dataByte[++k];
                    union.Byte2 = dataByte[++k];
                    union.Byte1 = dataByte[++k];
                    ChannelInfo[0].data.Add(union.DataInt);
                    //ChannelInfo[0].data.Add(BitConverter.ToInt64(dataByte.Skip(++k).Take(8).ToArray(), 0));
                    //k += 7;
                    //item.data.Add(union.DataInt);
                }
                k = dataByte.Length / 4 - 1;
                for (int l = 0; l < dataLength; l++)
                {
                    union.Byte8 = dataByte[++k];
                    union.Byte7 = dataByte[++k];
                    union.Byte6 = dataByte[++k];
                    union.Byte5 = dataByte[++k];
                    union.Byte4 = dataByte[++k];
                    union.Byte3 = dataByte[++k];
                    union.Byte2 = dataByte[++k];
                    union.Byte1 = dataByte[++k];
                    ChannelInfo[1].data.Add(union.DataInt);
                    //ChannelInfo[1].data.Add(BitConverter.ToInt64(dataByte.Skip(++k).Take(8).ToArray(), 0));
                    //k += 7;
                }
                k = dataByte.Length / 2 - 1;
                for (int l = 0; l < dataLength; l++)
                {
                    union.Byte8 = dataByte[++k];
                    union.Byte7 = dataByte[++k];
                    union.Byte6 = dataByte[++k];
                    union.Byte5 = dataByte[++k];
                    union.Byte4 = dataByte[++k];
                    union.Byte3 = dataByte[++k];
                    union.Byte2 = dataByte[++k];
                    union.Byte1 = dataByte[++k];
                    ChannelInfo[2].data.Add(union.DataInt);
                    //ChannelInfo[2].data.Add(BitConverter.ToInt64(dataByte.Skip(++k).Take(8).ToArray(), 0));
                    //k += 7;
                }
                k = dataByte.Length * 3 / 4 - 1;
                for (int l = 0; l < dataLength; l++)
                {
                    union.Byte8 = dataByte[++k];
                    union.Byte7 = dataByte[++k];
                    union.Byte6 = dataByte[++k];
                    union.Byte5 = dataByte[++k];
                    union.Byte4 = dataByte[++k];
                    union.Byte3 = dataByte[++k];
                    union.Byte2 = dataByte[++k];
                    union.Byte1 = dataByte[++k];
                    ChannelInfo[3].data.Add(union.DataInt);
                    //ChannelInfo[3].data.Add(BitConverter.ToInt64(dataByte.Skip(++k).Take(8).ToArray(), 0));
                    //k += 7;
                }
                //for (int n = 0; n < 2000; n++)
                //{
                //    ChannelInfo[0].data.Add(0);
                //    ChannelInfo[1].data.Add(0);
                //    ChannelInfo[2].data.Add(0);
                //    ChannelInfo[3].data.Add(0);
                //}

            }
            catch
            {
                return;
            }
        }
        
    }
}
