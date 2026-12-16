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
using Volo.Abp.EventBus.Local;

namespace AnalysisSystem.Domain.Aggregates
{
    public class DetectionTask : Entity<string>
    {
        [NotMapped]
        public ILocalEventBus LocalEventBus { get; set; }

        public string ProcessId { get; set; }
        public string? LidarCode { get; }

        public string? DetectMode { get; }
        public int FullAngle { get; }
        public string? Remark { get; }

        public DateTime StartTime
        {
            get;
        }

        public DateTime EndTime
        {
            get;
        }

        public ICollection<ProcessedData> ProcessedDatas { get; set; }
        public virtual ICollection<StillData> StillDatas { get; set; }

        public DetectionTask() { ProcessedDatas = new List<ProcessedData>(); StillDatas = new List<StillData>(); }

        public DetectionTask(string processId, string detectMode, int fullAngle, DateTime startTime, DateTime endTime, ICollection<ProcessedData> dataProduct = null, ICollection<StillData> stillDatas = null)
        {
            ProcessId = Check.NotNullOrWhiteSpace(processId, nameof(processId));
            DetectMode = Check.NotNullOrWhiteSpace(detectMode, nameof(detectMode));
            FullAngle = fullAngle;
            StartTime = startTime;
            EndTime = endTime;
            ProcessedDatas = dataProduct;
            StillDatas = stillDatas;

            //PublishDetectionTaskCreatedEvent();
        }

        private void PublishDetectionTaskCreatedEvent()
        {
            //DetectionTask 不是 AggregateRoot ，所以 LocalEventBus 无法通过属性注入
            //因此无法在领域类型中实现领域事件通知，可在Respository中数据插入完成后添加领域事件通知
            if (LocalEventBus != null)
            {
                LocalEventBus.PublishAsync(new DetectionTaskCreatedEvent(this));
            }
        }

        public void SetProcessedDatas(ICollection<ProcessedData> dataProduct = null, ICollection<StillData> dataStills = null)
        {
            ProcessedDatas = dataProduct;
            StillDatas = dataStills;
        }

        public void AddProcessedDatas(ICollection<ProcessedData> dataProduct = null, ICollection<StillData> dataStills = null)
        {
            if (dataProduct != null)
            {
                if (ProcessedDatas == null)
                    ProcessedDatas = new List<ProcessedData>();
                for (int i = 0; i < dataProduct.Count; i++)
                {
                    ProcessedDatas.Add(dataProduct.ElementAt(i));
                }
            }
            if (dataStills != null)
            {
                if (StillDatas == null)
                    StillDatas = new List<StillData>();
                for (int i = 0; i < dataStills.Count; i++)
                {
                    StillDatas.Add(dataStills.ElementAt(i));
                }
            }
        }
    }
}
