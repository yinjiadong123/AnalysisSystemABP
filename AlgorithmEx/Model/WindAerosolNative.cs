using System.Runtime.InteropServices;

namespace AlgorithmEx.Model
{
    internal static class WindAerosolNative
    {
        private const string LinuxLibrary = "dll/libWindAerosolAnalysis.so";
        private static readonly bool IsLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

        public static void FunPreProcessing(double[] SignalOutput, double[] RCSOutput, double[] RAWOutput, double[] DistanceKMInput, double[] LidarDataInput, double[] OverlapInput, double NoisekmMinInput, double NoisekmMaxInput, double FixZerokmInput, double LCInput, int ArrayLen)
        {
            if (IsLinux) Linux.FunPreProcessing(SignalOutput, RCSOutput, RAWOutput, DistanceKMInput, LidarDataInput, OverlapInput, NoisekmMinInput, NoisekmMaxInput, FixZerokmInput, LCInput, ArrayLen);
            else CPPDLL_Windy.FunPreProcessing(SignalOutput, RCSOutput, RAWOutput, DistanceKMInput, LidarDataInput, OverlapInput, NoisekmMinInput, NoisekmMaxInput, FixZerokmInput, LCInput, ArrayLen);
        }

        public static void FunGetCLDPBL(double[] CLDmaskOutput, double[] DataoutOutput, double[] DistanceKMInput, double[] SignalInput, double BGInput, double[] SNRInput, double VcirInput, double PBLMinKmInput, double PBLMaxKmInput, double[] overlapInput, int ArrayLen)
        {
            if (IsLinux) Linux.FunGetCLDPBL(CLDmaskOutput, DataoutOutput, DistanceKMInput, SignalInput, BGInput, SNRInput, VcirInput, PBLMinKmInput, PBLMaxKmInput, overlapInput, ArrayLen);
            else CPPDLL_Windy.FunGetCLDPBL(CLDmaskOutput, DataoutOutput, DistanceKMInput, SignalInput, BGInput, SNRInput, VcirInput, PBLMinKmInput, PBLMaxKmInput, overlapInput, ArrayLen);
        }

        public static void FunGetExtAndSctt(double[] AerExtOutput, double[] AerScttOutput, double[] DistanceKMInput, double[] SignalInput, double[] SNRInput, double[] CalParaInput, int ArrayLen)
        {
            if (IsLinux) Linux.FunGetExtAndSctt(AerExtOutput, AerScttOutput, DistanceKMInput, SignalInput, SNRInput, CalParaInput, ArrayLen);
            else CPPDLL_Windy.FunGetExtAndSctt(AerExtOutput, AerScttOutput, DistanceKMInput, SignalInput, SNRInput, CalParaInput, ArrayLen);
        }

        public static void FunGetVIS(double[] VISOutput, double[] DistanceKMInput, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double WavelenInput, double GainValueInput, int ArrayLen)
        {
            if (IsLinux) Linux.FunGetVIS(VISOutput, DistanceKMInput, AersolExtincInput, CLDornotInput, CLDmaskInput, WavelenInput, GainValueInput, ArrayLen);
            else CPPDLL_Windy.FunGetVIS(VISOutput, DistanceKMInput, AersolExtincInput, CLDornotInput, CLDmaskInput, WavelenInput, GainValueInput, ArrayLen);
        }

        public static void FunGetPMData(double[] PMoutPut, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double[] PMparaInput, int ArrayLen)
        {
            if (IsLinux) Linux.FunGetPMData(PMoutPut, AersolExtincInput, CLDornotInput, CLDmaskInput, PMparaInput, ArrayLen);
            else CPPDLL_Windy.FunGetPMData(PMoutPut, AersolExtincInput, CLDornotInput, CLDmaskInput, PMparaInput, ArrayLen);
        }

        public static void FunPreOverlap(double[] NewOverlapOutput, double[] OrgOverlapInput, double[] DistanceKMInput, int ArrayLen1, int ArrayLen2)
        {
            if (IsLinux) Linux.FunPreOverlap(NewOverlapOutput, OrgOverlapInput, DistanceKMInput, ArrayLen1, ArrayLen2);
            else CPPDLL_Windy.FunPreOverlap(NewOverlapOutput, OrgOverlapInput, DistanceKMInput, ArrayLen1, ArrayLen2);
        }

        private static class Linux
        {
            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunPreProcessing(double[] SignalOutput, double[] RCSOutput, double[] RAWOutput, double[] DistanceKMInput, double[] LidarDataInput, double[] OverlapInput, double NoisekmMinInput, double NoisekmMaxInput, double FixZerokmInput, double LCInput, int ArrayLen);

            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunGetCLDPBL(double[] CLDmaskOutput, double[] DataoutOutput, double[] DistanceKMInput, double[] SignalInput, double BGInput, double[] SNRInput, double VcirInput, double PBLMinKmInput, double PBLMaxKmInput, double[] overlapInput, int ArrayLen);

            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunGetExtAndSctt(double[] AerExtOutput, double[] AerScttOutput, double[] DistanceKMInput, double[] SignalInput, double[] SNRInput, double[] CalParaInput, int ArrayLen);

            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunGetVIS(double[] VISOutput, double[] DistanceKMInput, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double WavelenInput, double GainValueInput, int ArrayLen);

            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunGetPMData(double[] PMoutPut, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double[] PMparaInput, int ArrayLen);

            [DllImport(LinuxLibrary, CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
            internal static extern void FunPreOverlap(double[] NewOverlapOutput, double[] OrgOverlapInput, double[] DistanceKMInput, int ArrayLen1, int ArrayLen2);
        }
    }
}
