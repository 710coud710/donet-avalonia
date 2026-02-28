using System;
using System.Collections.Generic;

namespace Auto.Models;

public class TestStep
{
    public string Name { get; set; } = string.Empty;
    public string ModuleType { get; set; } = string.Empty;
    public int Timeout { get; set; } = 5000;
    public int Retry { get; set; } = 1;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public TestStepStatus Status { get; set; } = TestStepStatus.Pending;
    public string? Message { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

public enum TestStepStatus
{
    Pending,
    Running,
    Passed,
    Failed,
    Skipped
}
