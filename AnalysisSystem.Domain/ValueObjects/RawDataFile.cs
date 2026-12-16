
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.ValueObjects
{
    public class RawDataFile : ValueObject
    {
        public string FileName { get; }
        public string FilePath { get; }
        public string Content { get; }
        public string FormatType { get; }
        public long FileSize { get; }
        public DateTime CreationTime { get; }
        public DateTime LastModifiedTime { get; }

        public RawDataFile(
            string fileName,
            string filePath,
            string content,
            string format,
            long fileSize,
            DateTime creationTime,
            DateTime lastModifiedTime)
        {
            FileName = fileName;
            FilePath = filePath;
            Content = content;
            FormatType = format;
            FileSize = fileSize;
            CreationTime = creationTime;
            LastModifiedTime = lastModifiedTime;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return FileName;
            yield return FilePath;
            yield return Content;
            yield return FormatType;
            yield return FileSize;
            yield return CreationTime;
            yield return LastModifiedTime;
        }
    }
}
