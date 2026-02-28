using System;
using System.IO;

namespace Auto.Services;

public class LoggerService
{
    private readonly string _logDirectory;
    private string? _currentLogFile;

    public event EventHandler<string>? LogReceived;

    public LoggerService(string logDirectory = "Logs")
    {
        _logDirectory = logDirectory;
        if (!Directory.Exists(_logDirectory))
        {
            Directory.CreateDirectory(_logDirectory);
        }
    }

    public void StartNewSession(string stationId, string? serialNumber = null)
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = serialNumber != null 
            ? $"{stationId}_{serialNumber}_{timestamp}.log"
            : $"{stationId}_{timestamp}.log";
        
        _currentLogFile = Path.Combine(_logDirectory, fileName);
        
        Log($"=== Test Session Started ===");
        Log($"Station: {stationId}");
        Log($"Serial: {serialNumber ?? "N/A"}");
        Log($"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Log($"================================");
    }

    public void Log(string message)
    {
        string logEntry = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
        
        LogReceived?.Invoke(this, logEntry);

        if (_currentLogFile != null)
        {
            try
            {
                File.AppendAllText(_currentLogFile, logEntry + Environment.NewLine);
            }
            catch
            {
            }
        }
    }

    public void LogStep(string stepName, string status, string message)
    {
        Log($"[{stepName}] {status} - {message}");
    }
}
