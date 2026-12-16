using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    public class WindyRawDataDto
    {
        public string lidar_code { get; set; }
        public string process_id { get; set; }
        public DateTime detect_time { get; set; }
        public string data_path { get; set; }
        public int source_type { get; set; }
        public int data_type { get; set; }
        /// <summary>
        /// 该基数据文件解析出的产品数据（JSON 字符串，由 ProductsData 序列化而来）
        /// </summary>
        public string product_data { get; set; }
    }
}
