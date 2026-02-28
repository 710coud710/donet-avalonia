using Auto.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Auto.Modules;

public class ContinuityStep : ITestStep
{
    public string Name => "Continuity Check";

    public async Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters)
    {
        var result = new TestResult { StartTime = DateTime.Now };

        try
        {
            double maxResistance = parameters.ContainsKey("MaxResistance") 
                ? Convert.ToDouble(parameters["MaxResistance"]) 
                : 1.0;

            await Task.Delay(600);

            Random random = new Random();
            double measuredResistance = random.NextDouble() * maxResistance * 1.5;

            bool passed = measuredResistance <= maxResistance;

            result.IsSuccess = passed;
            result.Message = passed 
                ? $"Continuity OK: {measuredResistance:F3}Ω (Max: {maxResistance}Ω)"
                : $"Continuity FAILED: {measuredResistance:F3}Ω (Max: {maxResistance}Ω)";
            result.Value = measuredResistance;
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Message = "Continuity check failed";
            result.ErrorDetails = ex.Message;
        }

        result.EndTime = DateTime.Now;
        return result;
    }
}
