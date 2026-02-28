using Auto.Models;
using Auto.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Auto.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly TestEngine _testEngine;
    private readonly LoggerService _logger;
    private readonly ModuleLoader _moduleLoader;

    private string _stationName = "Test Station";
    private string _configPath = "Config/stationA.json";
    private string _serialNumber = "";
    private string _logText = "";
    private bool _isTestRunning = false;
    private string _testResult = "Ready";
    private string _testResultColor = "#808080";

    public ObservableCollection<TestStep> TestSteps { get; } = new();
    public ObservableCollection<string> AvailableModules { get; } = new();

    public string StationName
    {
        get => _stationName;
        set => SetProperty(ref _stationName, value);
    }

    public string ConfigPath
    {
        get => _configPath;
        set => SetProperty(ref _configPath, value);
    }

    public string SerialNumber
    {
        get => _serialNumber;
        set => SetProperty(ref _serialNumber, value);
    }

    public string LogText
    {
        get => _logText;
        set => SetProperty(ref _logText, value);
    }

    public bool IsTestRunning
    {
        get => _isTestRunning;
        set => SetProperty(ref _isTestRunning, value);
    }

    public string TestResult
    {
        get => _testResult;
        set => SetProperty(ref _testResult, value);
    }

    public string TestResultColor
    {
        get => _testResultColor;
        set => SetProperty(ref _testResultColor, value);
    }

    public ICommand LoadConfigCommand { get; }
    public ICommand StartTestCommand { get; }
    public ICommand ClearLogCommand { get; }
    public ICommand AddStepCommand { get; }
    public ICommand RemoveStepCommand { get; }

    public MainWindowViewModel()
    {
        _logger = new LoggerService();
        _moduleLoader = new ModuleLoader();
        _testEngine = new TestEngine(_moduleLoader, _logger);

        _logger.LogReceived += OnLogReceived;
        _testEngine.StepStarted += OnStepStarted;
        _testEngine.StepCompleted += OnStepCompleted;
        _testEngine.TestCompleted += OnTestCompleted;

        LoadConfigCommand = new RelayCommand(async () => await LoadConfigAsync());
        StartTestCommand = new RelayCommand(async () => await StartTestAsync(), () => !IsTestRunning);
        ClearLogCommand = new RelayCommand(async () => { LogText = ""; await Task.CompletedTask; });
        AddStepCommand = new RelayCommand<string>(AddStep);
        RemoveStepCommand = new RelayCommand<TestStep>(RemoveStep);

        LoadAvailableModules();
        AppendLog("System initialized. Load config to begin.");
    }

    private void LoadAvailableModules()
    {
        var modules = _moduleLoader.GetAvailableModules();
        AvailableModules.Clear();
        foreach (var module in modules)
        {
            AvailableModules.Add(module);
        }
    }

    private async Task LoadConfigAsync()
    {
        AppendLog($"Loading config from: {ConfigPath}");
        
        bool success = await _testEngine.LoadConfigAsync(ConfigPath);
        
        if (success)
        {
            var config = _testEngine.GetCurrentConfig();
            if (config != null)
            {
                StationName = config.StationName;
                TestSteps.Clear();
                foreach (var step in config.TestSteps)
                {
                    TestSteps.Add(step);
                }
                AppendLog($"✅ Config loaded: {TestSteps.Count} steps");
                TestResult = "Config Loaded";
                TestResultColor = "#2196F3";
            }
        }
        else
        {
            AppendLog("❌ Failed to load config");
        }
    }

    private async Task StartTestAsync()
    {
        if (TestSteps.Count == 0)
        {
            AppendLog("No test steps loaded. Please load config first.");
            return;
        }

        IsTestRunning = true;
        TestResult = "RUNNING...";
        TestResultColor = "#FF9800";

        foreach (var step in TestSteps)
        {
            step.Status = TestStepStatus.Pending;
            step.Message = null;
        }

        await _testEngine.RunTestAsync(SerialNumber);

        IsTestRunning = false;
    }

    private void OnLogReceived(object? sender, string log)
    {
        AppendLog(log);
    }

    private void OnStepStarted(object? sender, TestStep step)
    {
        AppendLog($"▶️ Starting: {step.Name}");
    }

    private void OnStepCompleted(object? sender, TestStep step)
    {
        var stepInList = TestSteps.FirstOrDefault(s => s.Name == step.Name);
        if (stepInList != null)
        {
            stepInList.Status = step.Status;
            stepInList.Message = step.Message;
            stepInList.StartTime = step.StartTime;
            stepInList.EndTime = step.EndTime;
        }
    }

    private void OnTestCompleted(object? sender, bool passed)
    {
        TestResult = passed ? "PASSED" : "FAILED";
        TestResultColor = passed ? "#4CAF50" : "#F44336";
        AppendLog($"Test completed: {TestResult}");
    }

    private void AppendLog(string message)
    {
        LogText += message + Environment.NewLine;
    }

    private void AddStep(string? moduleType)
    {
        if (string.IsNullOrEmpty(moduleType)) return;

        var newStep = new TestStep
        {
            Name = $"Step {TestSteps.Count + 1}",
            ModuleType = moduleType,
            Timeout = 5000,
            Retry = 1
        };

        TestSteps.Add(newStep);
        AppendLog($"Added step: {newStep.Name} ({moduleType})");
    }

    private void RemoveStep(TestStep? step)
    {
        if (step != null && TestSteps.Contains(step))
        {
            TestSteps.Remove(step);
            AppendLog($"Removed step: {step.Name}");
        }
    }
}

public class RelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public async void Execute(object? parameter)
    {
        await _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;

    public void Execute(object? parameter)
    {
        _execute((T?)parameter);
    }
}
