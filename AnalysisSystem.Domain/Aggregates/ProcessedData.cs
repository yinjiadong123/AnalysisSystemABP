using AnalysisSystem.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.Aggregates
{
    public class ProcessedData : ValueObject
    {
       
        public DateTime DetectTime { get; set; }
        // 数据内容
        public DataProduct Content { get; }

        //public DeviceLocation Location { get; set; }
        public ProcessedData() { }
        public ProcessedData(string processId,DateTime detectTime, DataProduct content)
        {
            //ProcessID = processId;
            DetectTime = detectTime;
            Content = content;
            //Location = new DeviceLocation();
        }

        //public override object[] GetKeys()
        //{
        //    return new object[] { ProcessID, DetectTime };
        //}

        // ✅ 由 DetectTime + Content 定义相等性
        protected override IEnumerable<object> GetAtomicValues()
        {
            //yield return ProcessID;
            yield return DetectTime;
            yield return Content;  // Content 自身也是值对象
            //yield return Location;
        }

       
    }
}
