
using AlgorithmEx.Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    public class OriginalDataFactory<T>
    {
        private static object syncObj = new object();
        private static OriginalDataBase instance = null;
        public static OriginalDataBase GetInstance()
        {
            lock (syncObj)
            {
                if (instance == null)
                {
                    instance = CreateOriginalData();
                }
            }
            return instance;
        }

        static OriginalDataBase CreateOriginalData()
        {
            //LoadConfig();
            return AssemblyHelper.GetChild<OriginalDataBase>(typeof(T).ToString());
            //return ReflectionHelper.CreateInstance<SqlBuilderBase>(path, className);
        }
    }
}
