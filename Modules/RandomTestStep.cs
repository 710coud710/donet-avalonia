using Auto.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Auto.Modules;

public class RandomTestStep : ITestStep
{
    public string Name => "Random Test";

    public async Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters)
    {
        var result = new TestResult { StartTime = DateTime.Now };

        try
        {
            int passRate = parameters.ContainsKey("PassRate") 
                ? Convert.ToInt32(parameters["PassRate"]) 
                : 80;

            await Task.Delay(800);

            Random random = new Random();
            bool passed = random.Next(100) < passRate;

            result.IsSuccess = passed;
            result.Message = passed 
                ? $"Random test PASSED (Pass rate: {passRate}%)"
                : $"Random test FAILED (Pass rate: {passRate}%)";
            result.Value = passed;
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Message = "Random test error";
            result.ErrorDetails = ex.Message;
        }

        result.EndTime = DateTime.Now;
        return result;
    }
}
