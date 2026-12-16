using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.ValueObjects
{
    public class TaskTimeRange : ValueObject
    {
        public DateTime StartTime { get;  set; }
        public DateTime EndTime { get;  set; }
        public TimeSpan Duration => EndTime - StartTime;
        public TaskTimeRange()
        { }
        public TaskTimeRange(DateTime startTime, DateTime endTime)
        {
            if (endTime <= startTime)
                throw new ArgumentException("结束时间必须大于开始时间");

            StartTime = startTime;
            EndTime = endTime;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return StartTime;
            yield return EndTime;
        }
    }
}
