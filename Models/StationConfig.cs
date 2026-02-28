using System.Collections.Generic;

namespace Auto.Models;

public class StationConfig
{
    public string StationId { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public List<TestStep> TestSteps { get; set; } = new();
    public Dictionary<string, string> GlobalSettings { get; set; } = new();
}
