using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmEx.Algorithm
{
    public static class AlgorithmBaseExtend
    {
        public static string GetParamater(this AlgorithmBase algorithmBase)
        {
            return algorithmBase.paramaters.GetParamaters();
        }

        public static bool UpdateParamater(this AlgorithmBase algorithmBase,string paramatersCmds)
        {
            //return algorithmBase.paramaters;
            return algorithmBase.paramaters.UpdateParamaters(paramatersCmds);
        }

        //public static string GetParamater(this AlgorithmWindy algorithmBase)
        //{
        //    //return algorithmBase.paramaters.GetParamaters();
        //}

        //public static bool UpdateParamater(this AlgorithmWindy algorithmBase, string paramatersCmds)
        //{
        //    //return algorithmBase.paramaters;
        //    //return algorithmBase.paramaters.UpdateParamaters(paramatersCmds);
        //}
    }
}
