
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Models
{
	public class Common
	{
		public const string FlagStr = "_BAK";

        public static string GetRelativePath(string pathA, string pathB)
        {
            string[] pathAArray = pathA.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            string[] pathBArray = pathB.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);

            int s = pathAArray.Length >= pathBArray.Length ? pathBArray.Length : pathAArray.Length;

            int closestRootIndex = -1;
            for (int i = 0; i < s; i++)
            {
                if (pathAArray[i] == pathBArray[i])
                {
                    closestRootIndex = i;
                }
                else
                {
                    break;
                }
            }
            string pathADepth = string.Empty;
            for (int i = 0; i < pathAArray.Length; i++)
            {
                if (i > closestRootIndex + 1)
                {
                    pathADepth += "../";
                }
            }

            string pathBDepth = string.Empty;
            for (int i = closestRootIndex + 1; i < pathBArray.Length; i++)
            {
                pathBDepth += "/" + pathBArray[i];
            }

            pathBDepth = pathBDepth.Substring(1);

            return pathADepth + pathBDepth;
        }

        public static void PrintErrorMessage(Exception ex, string str)
        {
            string err = str + " " + ex.Message;
            if (ex.InnerException != null)
            {
                err += "——" + ex.InnerException.Message;
            }
            //LogHelper.System(err);
        }
    }
}
