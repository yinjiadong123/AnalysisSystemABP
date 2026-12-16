using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.Tools
{
    public class DateTimeUtil
    {
        /// <summary>
        /// 将时间戳转换为当前时间
        /// </summary>
        /// <param name="timeStamp">时间戳，1970年1月1日0时为起始计数基准点到当前时刻的总秒数</param>
        /// <returns></returns>
        public static DateTime CovertTimeStampToLocalTime(long timestamp)
        {
            DateTime timeSeconds = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
            return timeSeconds.AddSeconds(timestamp).ToLocalTime();
        }

        /// <summary>
        /// 将北京时间转换为UTC时间
        /// </summary>
        /// <param name="beijingTime">北京时间</param>
        /// <returns></returns>
        public static DateTime CovertBeiJingTimeToUTC(DateTime beijingTime)
        {
            return TimeZoneInfo.ConvertTimeToUtc(beijingTime);
        }

        /// <summary>
        /// UTC时间转北京时间
        /// </summary>
        /// <param name="utcTime"></param>
        /// <returns></returns>
        public static DateTime CovertUTCToBeiJingTime(DateTime utcTime)
        {
            //TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("China Standard Time");
            //return TimeZoneInfo.ConvertTime(utcTime, TimeZoneInfo.Utc, tzi);
            return utcTime.AddHours(8);
        }

        /// <summary>
        /// UTC时间戳转换为北京时间
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static DateTime CovertUTCTimeStampToLocalTime(long timestamp)
        {
            DateTime dtStart = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Local);
            long lTime = long.Parse(timestamp + "0000000");
            TimeSpan timeSpan = new TimeSpan(lTime);
            DateTime targetDt = dtStart.Add(timeSpan).AddHours(8);
            return targetDt;
        }

        /// <summary>
        /// 转换为时间戳，1970年1月1日0时为起始计数基准点到当前时刻的总秒数
        /// </summary>
        /// <param name="dateTime">时间</param>
        /// <returns></returns>
        public static double CovertDateTimeToTimeStamp(DateTime dateTime)
        {
            return (dateTime - new DateTime(1970, 1, 1)).TotalSeconds;
            //return dateTime.Subtract(DateTime.Parse("1970-1-1")).TotalSeconds;
        }

        /// <summary>
        /// 时间戳相差的毫秒数
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static double MillisecondsDiff(DateTime startTime, DateTime endTime)
        {
            TimeSpan timeDifference = endTime - startTime;
            double millisecondsDifference = timeDifference.TotalMilliseconds;
            return millisecondsDifference;
        }

        /// <summary>
        /// 儒略日（Julian）表示，自1970年1月1日开始，每增加1天，计数增加1。 --- 状态文件用
        /// </summary>
        /// <param name="today"></param>
        /// <returns></returns>
        public static double CalcJulian(DateTime today)
        {
            DateTime epoch = new DateTime(1970, 1, 1);

            TimeSpan ts = today - epoch;
            return ts.TotalDays;
        }

        /// <summary>
        /// 两个时间相差的秒数
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static int CalcDiffSeconds(DateTime startTime, DateTime endTime)
        {
            TimeSpan timeDifference = endTime - startTime;
            double secondsDifference = timeDifference.TotalSeconds;
            return Convert.ToInt32(secondsDifference);
        }

    }
}
