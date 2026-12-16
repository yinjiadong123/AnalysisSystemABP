using AnalysisSystem.Application.Profiles;
using AutoMapper;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class WindyDetectionTaskProfileTests
{
    [Fact]
    public void Task_profile_passes_automapper_configuration_validation()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<WindyDetectionTaskProfile>());
        configuration.AssertConfigurationIsValid();
    }
}
