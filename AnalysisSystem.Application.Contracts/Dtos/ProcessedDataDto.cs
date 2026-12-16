using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    public class ProcessedDataDto
    {
        public DataProductDto DataProduct { get; set; }
        //public string ProcessID { get; set; }
        
        public DateTime DetectTime { get; set; }
        
    }
}
