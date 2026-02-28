using Auto.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Auto.Modules;

public class VoltageStep : ITestStep
{
    public string Name => "Voltage Check";

    public async Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters)
    {
        var result = new TestResult { StartTime = DateTime.Now };

        try
        {
            double expectedVoltage = parameters.ContainsKey("ExpectedVoltage") 
                ? Convert.ToDouble(parameters["ExpectedVoltage"]) 
                : 5.0;

            double tolerance = parameters.ContainsKey("Tolerance") 
                ? Convert.ToDouble(parameters["Tolerance"]) 
                : 0.1;

            await Task.Delay(500);
            
            Random random = new Random();
            double measuredVoltage = expectedVoltage + (random.NextDouble() - 0.5) * tolerance * 2;

            bool isWithinTolerance = Math.Abs(measuredVoltage - expectedVoltage) <= tolerance;

            result.IsSuccess = isWithinTolerance;
            result.Message = isWithinTolerance 
                ? $"Voltage OK: {measuredVoltage:F3}V (Expected: {expectedVoltage}V ±{tolerance}V)"
                : $"Voltage OUT OF RANGE: {measuredVoltage:F3}V (Expected: {expectedVoltage}V ±{tolerance}V)";
            result.Value = measuredVoltage;
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Message = "Voltage check failed";
            result.ErrorDetails = ex.Message;
        }

        result.EndTime = DateTime.Now;
        return result;
    }
}
