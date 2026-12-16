using AlgorithmEx;
using AlgorithmEx.Model;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace AnalysisSystem.Application.Services
{
    public interface IDataParseDomainService : IDomainService
    {
        //Task<DataProduct[]> ParseRawDataAsync(string[] rawData);

        //Task<AlgorithmBase> ParseRawData2TaskAsync(string[] rawData);

        //Task<bool> ValidateDataQualityAsync(DataProduct processedData);
        //Task<string> DetectDataFormatAsync(string rawData);
    }
}
