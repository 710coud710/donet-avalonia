using Auto.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Auto.Modules;

public interface ITestStep
{
    string Name { get; }
    Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters);
}
