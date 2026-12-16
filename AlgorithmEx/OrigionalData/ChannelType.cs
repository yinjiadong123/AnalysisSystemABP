using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace AlgorithmEx.OrigionalData
{
    public class ChannelType : IDisposable
    {
        public int Active;//data set active (1 actived/0)
        public int PIA;//photon counting I Analog (1/0) 
        public int LaserType;//laser type 
        public int NumPoints;//number of data points
        public int Num1;//the number 1
        public int HPM;//High voltage of the PM (V)
        public float SpatialResolution;//bin width
        public string WaveLength;//wavelength (nm) followed by a period (.)
        public string WaveType;//waveType 0 or p or s
        public int ADCNumBits;//the number of bits of the ADC
        public float ShotsNum;//the number of shots
        public float ADCDLDR;//discriminator level or data range of the ADC
        public string Identifier;//device identificator
        public List<long> data;
        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Auto, Size = 32)]
        public struct Union
        {
            [FieldOffset(0)]
            public Int64 DataInt;
            [FieldOffset(7)]
            public Byte Byte1;
            [FieldOffset(6)]
            public Byte Byte2;
            [FieldOffset(5)]
            public Byte Byte3;
            [FieldOffset(4)]
            public Byte Byte4;
            [FieldOffset(3)]
            public Byte Byte5;
            [FieldOffset(2)]
            public Byte Byte6;
            [FieldOffset(1)]
            public Byte Byte7;
            [FieldOffset(0)]
            public Byte Byte8;
        }
        public void Dispose()
        {

        }
    }

    public class ChannelType4 : IDisposable
    {
        public int Active;//data set active (1 actived/0)
        public int PIA;//photon counting I Analog (1/0) 
        public int LaserType;//laser type 
        public int NumPoints;//number of data points
        public int Num1;//the number 1
        public int HPM;//High voltage of the PM (V)
        public float SpatialResolution;//bin width
        public int WaveLength;//wavelength (nm) followed by a period (.)
        public string WaveType;//waveType 0 or p or s
        public int ADCNumBits;//the number of bits of the ADC
        public float ShotsNum;//the number of shots
        public float ADCDLDR;//discriminator level or data range of the ADC
        public string Identifier;//device identificator
        public List<float> data;
        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Auto, Size = 32)]
        public struct Union
        {
            [FieldOffset(0)]
            public Int32 DataInt;
            [FieldOffset(3)]
            public Byte Byte1;
            [FieldOffset(2)]
            public Byte Byte2;
            [FieldOffset(1)]
            public Byte Byte3;
            [FieldOffset(0)]
            public Byte Byte4;
        }
        public void Dispose()
        {

        }
    }
}
