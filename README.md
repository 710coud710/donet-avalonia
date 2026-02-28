# 🏭 Test Automation System

Hệ thống Test Automation dựa trên kiến trúc MVVM với Avalonia UI.

## 🎯 Tính năng chính

- ✅ **Config-driven**: Cấu hình test qua file JSON
- 🔌 **Module hóa**: Thêm test step mới dễ dàng
- 📊 **Realtime UI**: Hiển thị tiến trình test realtime
- 📝 **Logging**: Lưu log theo serial number
- 🎨 **Modern UI**: Giao diện đẹp, dễ sử dụng
- ⚙️ **Tùy chỉnh**: Thêm/xóa step trực tiếp trên UI

## 🏗 Cấu trúc project

```
Auto/
├── Models/              # Data models
│   ├── TestStep.cs
│   ├── TestResult.cs
│   └── StationConfig.cs
├── Modules/             # Test step modules
│   ├── ITestStep.cs
│   ├── DelayStep.cs
│   ├── VoltageStep.cs
│   ├── ContinuityStep.cs
│   └── RandomTestStep.cs
├── Services/            # Core engine
│   ├── TestEngine.cs
│   ├── ModuleLoader.cs
│   └── LoggerService.cs
├── ViewModels/          # MVVM ViewModels
│   ├── ViewModelBase.cs
│   └── MainWindowViewModel.cs
├── Converters/          # UI Converters
│   └── StatusConverters.cs
├── Config/              # Test configurations
│   ├── stationA.json
│   └── stationB.json
└── Logs/                # Test logs (auto-created)
```

## 🚀 Cách sử dụng

### 1. Build và chạy

```bash
dotnet restore
dotnet build
dotnet run
```

### 2. Sử dụng giao diện

1. **Load Config**: Nhập đường dẫn config và nhấn "Load Config"
2. **Nhập Serial**: Nhập serial number sản phẩm (optional)
3. **Start Test**: Nhấn nút "START TEST" để bắt đầu
4. **Theo dõi**: Xem tiến trình realtime ở panel giữa và log ở bên phải

### 3. Tùy chỉnh test steps

- **Thêm step**: Click nút "+" bên cạnh module ở panel trái
- **Xóa step**: Click nút 🗑️ trên mỗi step
- **Chỉnh sửa config**: Sửa file JSON trong thư mục `Config/`

## 📦 Các Module có sẵn

### DelayStep
Tạo độ trễ trong test sequence.

**Parameters:**
- `DelayMs` (int): Thời gian delay (milliseconds)

### VoltageStep
Kiểm tra điện áp.

**Parameters:**
- `ExpectedVoltage` (double): Điện áp mong đợi (V)
- `Tolerance` (double): Dung sai cho phép (V)

### ContinuityStep
Kiểm tra tính liên tục (continuity).

**Parameters:**
- `MaxResistance` (double): Điện trở tối đa cho phép (Ω)

### RandomTestStep
Test ngẫu nhiên (để demo).

**Parameters:**
- `PassRate` (int): Tỷ lệ pass (0-100%)

## 🔧 Tạo Module mới

Tạo file trong thư mục `Modules/` implement interface `ITestStep`:

```csharp
using Auto.Models;
using Auto.Modules;

public class MyCustomStep : ITestStep
{
    public string Name => "My Custom Test";

    public async Task<TestResult> ExecuteAsync(Dictionary<string, object> parameters)
    {
        var result = new TestResult { StartTime = DateTime.Now };
        
        try
        {
            // Your test logic here
            await Task.Delay(1000);
            
            result.IsSuccess = true;
            result.Message = "Test passed";
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Message = ex.Message;
        }
        
        result.EndTime = DateTime.Now;
        return result;
    }
}
```

Module sẽ tự động được load vào hệ thống!

## 📋 Format file Config

```json
{
  "StationId": "STATION_A",
  "StationName": "Test Station A",
  "Version": "1.0.0",
  "GlobalSettings": {
    "Timeout": "30000"
  },
  "TestSteps": [
    {
      "Name": "Step Name",
      "ModuleType": "VoltageStep",
      "Timeout": 5000,
      "Retry": 1,
      "Parameters": {
        "ExpectedVoltage": 5.0,
        "Tolerance": 0.2
      }
    }
  ]
}
```

## 🎨 Giao diện

- **Panel trái**: Configuration, control buttons, available modules
- **Panel giữa**: Test sequence với status realtime
- **Panel phải**: Execution log với timestamp

## 📊 Status của Test Step

- ⏸️ **Pending**: Chưa chạy
- ▶️ **Running**: Đang chạy
- ✅ **Passed**: Pass
- ❌ **Failed**: Fail
- ⏭️ **Skipped**: Bỏ qua

## 💾 Log Files

Log được lưu tự động trong thư mục `Logs/` với format:

```
STATION_A_SERIAL123_20260223_143052.log
```

## 🔥 Troubleshooting

### Build lỗi SSL/NuGet
```bash
dotnet nuget locals all --clear
dotnet restore --disable-parallel
```

### Không hiển thị UI
- Kiểm tra OutputType trong csproj phải là `WinExe`
- Kiểm tra TargetFramework là `net8.0`
- Chạy `dotnet build` trước khi `dotnet run`

## 📚 Kiến trúc MVVM

Hệ thống tuân theo nguyên tắc MVVM:
- **View** không chứa logic test
- **ViewModel** không giao tiếp thiết bị
- **Engine** không biết UI
- **Module** độc lập, có thể tái sử dụng
