using Auto.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Auto.Modules;

public class DelayStep : ITestStep
{
    public string Name => "Delay";

    public async Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters)
    {
        var result = new TestResult { StartTime = DateTime.Now };

        try
        {
            int delayMs = parameters.ContainsKey("DelayMs") 
                ? Convert.ToInt32(parameters["DelayMs"]) 
                : 1000;

            await Task.Delay(delayMs);

            result.IsSuccess = true;
            result.Message = $"Delayed for {delayMs}ms";
            result.Value = delayMs;
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Message = "Delay failed";
            result.ErrorDetails = ex.Message;
        }

        result.EndTime = DateTime.Now;
        return result;
    }
}
