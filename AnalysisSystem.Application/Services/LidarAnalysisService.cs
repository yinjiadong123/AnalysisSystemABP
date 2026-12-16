
using AlgorithmEx;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Services
{
    public class LidarAnalysisService<T> : IAnalysisService where T:AlgorithmBase
    {
        private readonly IConfigurationService _configuration;
        private readonly ILogger<DataParseBackgroundWorker> _logger;
        //private AlgorithmBase algorithm;
        //public LidarAnalysisService(AlgorithmBase algorithmBase) {
        //    algorithm=algorithmBase;    
        //}

        public LidarAnalysisService() {
            //注册实时解析

        }

        
        private void StayAnalysisingData(string monitorPath)
        { 
            
        }

    }
}
