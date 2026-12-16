using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace AnalysisSystem.Domain.Models
{
    [Table("detect_overview")]
    public class DetectOverview : AuditedAggregateRoot<Guid>
    {
        [Column("LidarCode")]
        public virtual string LidarCode { get; set; }

        [Column("DetectMode")]
        public virtual string DetectMode { get; set; }

        [Column("PROCESS_ID")]
        public virtual string ProcessID { get; set; }

        [Column("StartTime")]
        public virtual DateTime StartTime { get; set; }

        [Column("EndTime")]
        public virtual DateTime EndTime { get; set; }

        [Column("Remark")]
        public virtual string Remark { get; set; }

        [Column("StartAngle")]
        public virtual float StartAngle { get; set; }

        [Column("EndAngle")]
        public virtual float EndAngle { get; set; }

        [Column("IntervalAngle")]
        public virtual float IntervalAngle { get; set; }
    }
}
