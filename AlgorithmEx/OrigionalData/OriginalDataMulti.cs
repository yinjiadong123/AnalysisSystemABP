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
    public class OriginalDataMulti : OriginalDataBase
    {
        public OriginalDataMulti(string filename) : base(filename)
        {

        }

        public OriginalDataMulti(string filename, int length) : base(filename, length)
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
                Thread.Sleep(50);
                string[] infos = File.ReadAllLines(filename);
                DateTime time;
                if (DateTime.TryParse(infos[2].Substring(infos[2].IndexOf(':') + 1), out time))
                    StartDate = time.AddHours(8);


                string[] subinfos = infos[12].Split(new string[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                ChannelInfo = new ChannelType[subinfos.Length];
                for (int i = 0; i < ChannelInfo.Length; i++)
                {
                    ChannelType channel = new ChannelType();
                    channel.WaveType = subinfos[i];
                    ChannelInfo[i] = channel;
                }
                subinfos = infos[15].Split(new string[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                var gpsInfos = infos[7].Split(';')[0].Split(',');
                if (gpsInfos.Length > 1)
                {
                    Latitude = Convert.ToSingle(gpsInfos[0].Substring(gpsInfos[0].IndexOf('=') + 1));
                    Longitude = Convert.ToSingle(gpsInfos[1]);
                }

                for (int i = 0; i < ChannelInfo.Length; i++)
                {
                    ChannelInfo[i].ShotsNum = Convert.ToSingle(subinfos[i]);
                }

                for (int i = 19; i < infos.Length; i++)
                {
                    var channelDatas = infos[i].Split(new string[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                    try
                    {


                        for (int j = 0; j < channelDatas.Length; j++)
                        {
                            if (ChannelInfo[j].data == null)
                                ChannelInfo[j].data = new List<long>();
                            ChannelInfo[j].data.Add(Convert.ToInt64(channelDatas[j]));
                        }

                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
                //LogHelper.Info($"{Path.GetFileName(filename)}解析成功！");
            }
            catch (Exception e)
            {
                //LogHelper.Error(e.Message);
                //return;
                throw e;
            }
        }

    }
}
