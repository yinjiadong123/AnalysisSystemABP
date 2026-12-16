using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp;
using AnalysisSystem.Domain.ValueObjects;
using Volo.Abp.Domain.Entities;
using System.Net.Sockets;
using System.Collections.ObjectModel;
using AnalysisSystem.Domain.Events;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnalysisSystem.Domain.Aggregates
{
    public class WindyDetectionTask : Entity<string>
    {
        public string ProcessId { get; set; }
        public string? LidarCode { get; set; }

        public string? DetectMode { get; set; }
        public float StartAngle { get; set; }
        public float EndAngle { get; set; }
        public float StepAngle { get; set; }
        public string? Remark { get; set; }

        public DateTime StartTime
        {
            get;
        }

        public DateTime EndTime
        {
            get;set;
        }

        public ICollection<WindyRawData> WindyRawDatas { get; set; }

        

        public WindyDetectionTask()
        {
            WindyRawDatas = new List<WindyRawData>();
        }

        public WindyDetectionTask(string processId, string detectMode, DateTime startTime, DateTime endTime,
            float startAngle, float endAngle, float stepAngle)
        {
            ProcessId = Check.NotNullOrWhiteSpace(processId, nameof(processId));
            DetectMode = Check.NotNullOrWhiteSpace(detectMode, nameof(detectMode));
            StartTime = startTime;
            EndTime = endTime;
            StartAngle = startAngle;
            EndAngle = endAngle;
            StepAngle = stepAngle;
            WindyRawDatas = new List<WindyRawData>();
        }
    }
}
