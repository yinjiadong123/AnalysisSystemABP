using Abp.Domain.Values;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.Domain.Aggregates
{
    public class WindyRawData : Entity
    {
        public override object[] GetKeys()
        {
            // 返回实体的主键，此处假设使用 lidar_code + detect_time 作为复合主键
            return new object[] { process_id, detect_time };
        }
        public WindyRawData() { }

        public string lidar_code { get; set; }
        public string process_id { get; set; }
        public DateTime detect_time { get; set; }
        public string data_path { get; set; }
        public int source_type { get; set; }
        public int data_type { get; set; }
    }
}
