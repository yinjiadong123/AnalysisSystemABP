using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AnalysisSystem.Application.Tools
{
    /// <summary>
    /// 文件类
    /// </summary>
    public class FileHelper
    {
        #region 判断文件被占用
        // 判断文件是否打开
        [DllImport("kernel32.dll")]
        public static extern IntPtr _lopen(string lpPathlame, int iReadWrite);
        //关闭文件句柄
        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr hObject);
        // 常量
        public const int OF_READWRITE = 2;
        public const int OF_SHARE_DENY_NONE = 0x40;
        public static readonly IntPtr HFILE_ERROR = new IntPtr(-1);

        /// <summary>
        /// 判断文件是否被占用
        /// </summary>
        /// <param name="filePath">文件完整路径</param>
        /// <param name="timeOut">超时时间</param>
        /// <param name="sleepTime">等待时间</param>
        /// <returns>
        /// true:被占用。
        /// false:未被占用
        /// </returns>
        //public static bool WaitOne(String filePath, int timeOut = 30 * 1000, int sleepTime = 2 * 1000)
        //{
        //    int acc = timeOut / sleepTime;
        //    int i = 0;
        //    while (IsOccupied(filePath) && i < acc)
        //    {
        //        Thread.Sleep(sleepTime);
        //        i++;
        //    }
        //    return IsOccupied(filePath);
        //}

        /// <summary>
        /// 判断文件是否被占用
        /// </summary>
        /// <param name="filePath">文件完整路径</param>
        /// <param name="timeOut">超时时间</param>
        /// <param name="sleepTime">等待时间</param>
        /// <returns>
        /// true:被占用。
        /// false:未被占用
        /// </returns>
        public static bool WaitOne(String filePath, int timeOut = 30 * 1000, int sleepTime = 2 * 1000)
        {
            int acc = timeOut / sleepTime;
            int i = 0;
            while (IsOccupied(filePath) && i < acc)
            {
                Thread.Sleep(sleepTime);
                i++;
            }
            return IsOccupied(filePath);
        }

        //static bool IsOccupied(string filePath)
        //{
        //    IntPtr handler = _lopen(filePath, OF_READWRITE | OF_SHARE_DENY_NONE);
        //    CloseHandle(handler);
        //    return handler == HFILE_ERROR;
        //}

        static bool IsOccupied(string filePath)
        {
            FileStream stream = null;
            try
            {
                stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
                return false;
            }
            catch
            {
                return true;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }
        }

        #endregion

        private static object sync = new object();
        private static FileHelper _file;
        public static FileHelper GetInstance()
        {
            lock (sync)
            {
                if (_file == null)
                    _file = new FileHelper();
            }

            return _file;
        }


        #region 雷达帮助类
        private static Regex Regex0 = new Regex(@"^.+\d{10}\.\d{4}$");
        private static Regex Regex1 = new Regex(@"^.+\d{14}\..*$");
        private static Regex Regex2 = new Regex(@"^.+\.dat");
        private static Regex Regex4 = new Regex(@"^.+\.xlsx");
        private static Regex Regex5 = new Regex(@"^.+\.txt");
        private static Regex Regex3 = new Regex(@"^.+\.jpg");
        /// <summary>
        /// 根据雷达原始数据文件名获取采集时间
        /// </summary>
        /// <param name="fileName">原始数据路径</param>
        /// <returns></returns>
        public static DateTime GetDateStringByFilename(string fileName)
        {
            try
            {
                DateTime result;
                string timeString = Path.GetFileName(fileName.Replace('\\', Path.DirectorySeparatorChar));
                if (Regex0.IsMatch(fileName))
                {
                    timeString = timeString.Substring(timeString.IndexOf('2')).Replace(".", "");

                }
                else if (Regex1.IsMatch(fileName))
                {
                    timeString = timeString.Substring(timeString.IndexOf('.') - 14, 14);
                }
                else if (Regex2.IsMatch(fileName))//S001-SLB001-Standard-006-210901-234721.dat
                {
                    string[] subInfos = Path.GetFileNameWithoutExtension(fileName).Split('-');
                    timeString = $"20{subInfos[4]}{subInfos[5]}";
                    //timeString = timeString.Substring(timeString.IndexOf('2'), timeString.IndexOf('.') - timeString.IndexOf('2'));
                }
                else if (Regex4.IsMatch(fileName))//S001-SLB001-Standard-006-210901-234721.dat
                {
                    string[] subInfos = Path.GetFileNameWithoutExtension(fileName).Split('_');
                    timeString = subInfos[subInfos.Length-2];
                    //timeString = timeString.Substring(timeString.IndexOf('2'), timeString.IndexOf('.') - timeString.IndexOf('2'));
                }
                //else if (Regex3.IsMatch(fileName))//S001-SLB001-Standard-006-210901-234721.dat
                //{
                //    string name = Path.GetFileNameWithoutExtension(fileName);
                //    timeString = name.Split('_')[1];
                //}
                //气象局格式
                else
                {
                    string name = Path.GetFileNameWithoutExtension(fileName);
                    timeString = name.Split('_')[4];
                }
                result = DateTime.ParseExact(timeString, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
                return result;
            }
            catch (Exception e)
            {
                //LogHelper.Error(string.Format("FileHelper:文件{0}处理失败！", fileName));
                //TODO 文件名解析错误
                //throw e;
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// 根据雷达原始数据文件名获取雷达类型
        /// </summary>
        /// <param name="filename">原始数据路径</param>
        /// <returns></returns>
        public static string GetLidarType(string filename)
        {
            //if (filename.Split('.')[1].Contains("MPL"))
            if (Path.GetFileName(filename).ToLower().EndsWith("mpl"))
                return "MPL";
            else if (Path.GetFileName(filename).ToLower().EndsWith("vis"))
                return "VIS";
            else if (Path.GetFileName(filename).ToLower().EndsWith("o3"))
                return "O3";
            else if (Path.GetFileName(filename).ToLower().EndsWith("dat"))
                return "Multi";
            else if (Path.GetFileName(filename).ToLower().EndsWith("hpl"))
                return "HPL";
            else
                return "AGHJ";
        }

        /// <summary>
        /// 判断是否雷达气象局原始数据文件
        /// </summary>
        /// <param name="filename">原始数据路径</param>
        /// <param name="type">文件类型</param>
        /// <returns></returns>
        public static bool IsLidarFormatFile(string filename, string type)
        {
            if (filename.ToUpper().Contains(".BIN") && filename.ToUpper().Contains(type))
                return true;
            else
                return false;
        }

        /// <summary>
        /// 判断是否雷达原始数据文件
        /// </summary>
        /// <param name="filename">原始数据路径</param>
        /// <returns></returns>
        public static bool IsLidarFile(string filename)
        {
            return Regex0.IsMatch(filename) || Regex1.IsMatch(filename);
        }


        /// <summary>
        /// 从指定文件列表中获取雷达原始数据文件
        /// </summary>
        /// <param name="files">文件列表</param>
        /// <returns></returns>
        public static string[] GetLidarFiles(string[] files)
        {
            return files.Where(o => Regex0.IsMatch(o) || Regex1.IsMatch(o) || Regex2.IsMatch(o)).ToArray();
        }

        /// <summary>
        /// 将指定文件列表进行抽稀
        /// </summary>
        /// <param name="files">文件列表</param>
        /// <returns></returns>
        public static string[] FilterFile(string[] files)
        {
            if (files == null)
                return null;
            int tempcount = 0;

            if (files.Length > 1000)
            {
                tempcount = files.Length / 500;
                files = files.Where((o, i) => i % tempcount == 0).ToArray();
            }
            return files;
        }

        /// <summary>
        /// 根据文件路径名称判断当前探测模式
        /// </summary>
        /// <param name="path">路径名称</param>
        /// <returns></returns>
        public static string GetDetectModeByPath(string path)
        {
            path = path.ToUpper();
            if (path.Contains("STILL"))
                return "STILL";
            else if (path.Contains("H_SCAN"))
                return "H_SCAN";
            else if (path.Contains("V_SCAN"))
                return "V_SCAN";
            else if (path.Contains("VEHICLE"))
                return "V_VEHICLE";
            else
                return "STILL";
        }

        ///<summary>
            /// 根据时间获取模拟雷达原始数据
            /// </summary>
            /// <param name="filename">原始数据样例，判断扫描或者微脉冲数据</param>
            /// <param name="dt"></param>
            /// <returns></returns>
            public static string GetFilenameByTime(string filename, DateTime dt)
        {
            string file = "";
            if (Regex0.IsMatch(filename))//扫描雷达
                file = $"{Path.GetDirectoryName(filename)}\\{Path.GetFileName(filename).Substring(0, Path.GetFileName(filename).IndexOf('2'))}{dt.ToString("yyyyMMddHH.mmss")}";
            else
                file = $"{Path.GetDirectoryName(filename)}\\{Path.GetFileName(filename).Substring(0, Path.GetFileName(filename).IndexOf('2'))}{dt.ToString("yyyyMMddHHmmss")}.MPL";
            return file;
        }
        #endregion

        /// <summary>
        /// 剪切文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="newPath"></param>
        /// <param name="isDelete"></param>
        /// <returns></returns>
        public static bool CutFile(string file,string newPath,bool isDelete = true)
		{
            if (!Directory.Exists(newPath))
            {
                Directory.CreateDirectory(newPath);
            }

            if (!FileHelper.WaitOne(file))
            {
                FileInfo fileInfo = new FileInfo(file);
                string newFileName = Path.Combine(newPath, fileInfo.Name);

				if (File.Exists(newFileName))
                {
                    throw new IOException($"备份文件已存在，未覆盖: {newFileName}");
                }
                if (isDelete)
                {
                    File.Move(file, newFileName);
                }
				else
				{
                    File.Copy(file, newFileName);
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 文件根据创建时间排序
        /// </summary>
        /// <param name="dirs">文件夹</param>
        public static void SortAsFolderCreationTime(ref DirectoryInfo[] dirs)
        {
            Array.Sort(dirs, (x, y) => { return x.CreationTime.CompareTo(y.CreationTime); });
        }
    }
}
