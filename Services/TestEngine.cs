using Auto.Models;
using Auto.Modules;
using System.Text.Json;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Auto.Services;

public class TestEngine
{
    private readonly ModuleLoader _moduleLoader;
    private readonly LoggerService _logger;
    private StationConfig? _currentConfig;

    public event EventHandler<TestStep>? StepStarted;
    public event EventHandler<TestStep>? StepCompleted;
    public event EventHandler<bool>? TestCompleted;

    public TestEngine(ModuleLoader moduleLoader, LoggerService logger)
    {
        _moduleLoader = moduleLoader;
        _logger = logger;
    }

    public async Task<bool> LoadConfigAsync(string configPath)
    {
        try
        {
            if (!File.Exists(configPath))
            {
                _logger.Log($"Config file not found: {configPath}");
                return false;
            }

            string json = await File.ReadAllTextAsync(configPath);
            _currentConfig = JsonSerializer.Deserialize<StationConfig>(json);

            if (_currentConfig != null)
            {
                _logger.Log($"Config loaded: {_currentConfig.StationName} (v{_currentConfig.Version})");
                _logger.Log($"Total steps: {_currentConfig.TestSteps.Count}");
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.Log($"Failed to load config: {ex.Message}");
        }

        return false;
    }

    public StationConfig? GetCurrentConfig()
    {
        return _currentConfig;
    }

    public async Task<bool> RunTestAsync(string? serialNumber = null)
    {
        if (_currentConfig == null)
        {
            _logger.Log("No config loaded!");
            return false;
        }

        _logger.StartNewSession(_currentConfig.StationId, serialNumber);
        _logger.Log($"Starting test sequence with {_currentConfig.TestSteps.Count} steps...");

        bool allPassed = true;

        foreach (var step in _currentConfig.TestSteps)
        {
            step.Status = TestStepStatus.Running;
            step.StartTime = DateTime.Now;
            StepStarted?.Invoke(this, step);

            _logger.LogStep(step.Name, "STARTED", $"Module: {step.ModuleType}");

            var module = _moduleLoader.CreateModule(step.ModuleType);
            if (module == null)
            {
                step.Status = TestStepStatus.Failed;
                step.Message = $"Module '{step.ModuleType}' not found";
                step.EndTime = DateTime.Now;
                _logger.LogStep(step.Name, "FAILED", step.Message);
                StepCompleted?.Invoke(this, step);
                allPassed = false;
                break;
            }

            try
            {
                var result = await module.ExecuteAsync(step.Parameters);

                step.Status = result.IsSuccess ? TestStepStatus.Passed : TestStepStatus.Failed;
                step.Message = result.Message;
                step.EndTime = DateTime.Now;

                string status = result.IsSuccess ? "PASSED" : "FAILED";
                _logger.LogStep(step.Name, status, result.Message);

                StepCompleted?.Invoke(this, step);

                if (!result.IsSuccess)
                {
                    allPassed = false;
                    break;
                }
            }
            catch (Exception ex)
            {
                step.Status = TestStepStatus.Failed;
                step.Message = $"Exception: {ex.Message}";
                step.EndTime = DateTime.Now;
                _logger.LogStep(step.Name, "ERROR", ex.Message);
                StepCompleted?.Invoke(this, step);
                allPassed = false;
                break;
            }
        }

        string finalResult = allPassed ? "✅ PASSED" : "❌ FAILED";
        _logger.Log($"=== Test {finalResult} ===");
        TestCompleted?.Invoke(this, allPassed);

        return allPassed;
    }
}
