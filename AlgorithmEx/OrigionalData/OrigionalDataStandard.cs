using AlgorithmEx.OrigionalData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    public class OrigionalDataStandard : OriginalDataBase
    {
        public OrigionalDataStandard(string filename) : base(filename)
        { 
        
        }
        public override void analysisOriginalData(string filename)
        {
            var binBytes = File.ReadAllBytes(filename);
            ColumnCount= binBytes[59] * 256 + binBytes[58];
            //var pointCount = binBytes[59] * 256 + binBytes[58];
            Height = (binBytes[67] * 256 + binBytes[66]) / 100.0f;
            Longitude= BitConverter.ToInt32(binBytes, 22)/10000f;
            Latitude = BitConverter.ToInt32(binBytes, 26) /10000f;
            SeaLevel = BitConverter.ToInt32(binBytes, 30) /100;
            ProcessId = BitConverter.ToInt64(binBytes, 6);
            SiteName = BitConverter.ToInt32(binBytes,18).ToString();
            VertAngle = BitConverter.ToInt16(binBytes, 48);
            HoriAngle = BitConverter.ToInt16(binBytes, 50);
            DetectMode = BitConverter.ToInt16(binBytes, 36);
            ChannelInfo = new ChannelType[ColumnCount];
            StartDate = DateTime.MinValue.AddYears(1969).AddDays(BitConverter.ToInt16(binBytes, 46)).AddSeconds(BitConverter.ToInt32(binBytes, 38)) ;
            for (int j = 0; j < ColumnCount; j++)
            {
                ChannelInfo[j] = new ChannelType();
                ChannelInfo[j].SpatialResolution = Height;
                var pointCount = binBytes[75 + 16 * j] * 256 + binBytes[74 + 16 * j];
                ChannelInfo[j].NumPoints = pointCount;
                float[] data = new float[pointCount];
                ChannelInfo[j].WaveLength = (binBytes[63 + 16 * j] * 256 + binBytes[62 + 16 * j]).ToString();
                //ChannelInfo[j].WaveType =  GetWaveType(binBytes[65 + 16 * j] * 256 + binBytes[64 + 16 * j]);

                int startIndex = binBytes[73 + 16 * j] * 256 * 256 * 256 + binBytes[72 + 16 * j] * 256 * 256 + binBytes[71 + 16 * j] * 256 + binBytes[70 + 16 * j];
                byte[] temp = new byte[4 * pointCount];
                Array.Copy(binBytes, startIndex, temp, 0, temp.Length);
                for (int m = 0; m < pointCount; m++)
                {
                    data[m] = BitConverter.ToSingle(temp, 4 * m);
                }
                ChannelInfo[j].data=Array.ConvertAll( data,o=>Convert.ToInt64(o)).ToList();
            }
            //ChannelInfo[0].WaveType = "N";
            //ChannelInfo[1].WaveType = "S";
        }

        private string GetWaveType(int type)
        {
            if (type == 0)
                return "";
            else if (type == 1)
                return "P";
            else if (type == 2)
                return "S";
            else
                return "R";
        }
    }
}
