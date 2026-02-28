# 🚀 Quick Start Guide

## Chạy ứng dụng

```bash
cd D:\Beta\Auto
dotnet run
```

## Sử dụng giao diện

### 1. Load Configuration
- Nhập đường dẫn: `Config/stationA.json`
- Click nút **"📂 Load Config"**
- Xem danh sách test steps xuất hiện ở panel giữa

### 2. Nhập Serial Number (Optional)
- Nhập serial number vào ô "Serial Number"
- Ví dụ: `SN123456`

### 3. Chạy Test
- Click nút **"▶️ START TEST"** màu xanh lá
- Theo dõi tiến trình realtime:
  - Panel giữa: Status từng step
  - Panel phải: Log chi tiết

### 4. Kết quả
- Header hiển thị: **✅ PASSED** (xanh) hoặc **❌ FAILED** (đỏ)
- Log được lưu tự động trong thư mục `Logs/`

## Tùy chỉnh Test Steps

### Thêm Step
1. Xem danh sách modules ở panel trái
2. Click nút **"+"** bên cạnh module muốn thêm
3. Step mới xuất hiện ở panel giữa

### Xóa Step
- Click nút **🗑️** trên step cần xóa

### Sửa Config
Chỉnh sửa file `Config/stationA.json`:

```json
{
  "StationId": "STATION_A",
  "StationName": "Test Station A",
  "TestSteps": [
    {
      "Name": "Check Voltage",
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

## Các Module có sẵn

| Module | Mô tả | Parameters |
|--------|-------|------------|
| **DelayStep** | Tạo độ trễ | `DelayMs`: thời gian (ms) |
| **VoltageStep** | Kiểm tra điện áp | `ExpectedVoltage`, `Tolerance` |
| **ContinuityStep** | Kiểm tra continuity | `MaxResistance` (Ω) |
| **RandomTestStep** | Test ngẫu nhiên | `PassRate` (0-100%) |

## Config Files có sẵn

- `Config/stationA.json` - Full test sequence (6 steps)
- `Config/stationB.json` - Quick test (2 steps)

## Troubleshooting

### Ứng dụng không mở
```bash
dotnet clean
dotnet build
dotnet run
```

### Config không load được
- Kiểm tra đường dẫn file
- Đảm bảo file JSON đúng format
- Xem log ở panel phải để biết lỗi

### Test không chạy
- Đảm bảo đã load config trước
- Kiểm tra có ít nhất 1 test step

## Tính năng nổi bật

✅ **Realtime UI** - Xem tiến trình ngay lập tức  
✅ **Config-driven** - Không cần code để thay đổi test  
✅ **Module hóa** - Thêm test mới dễ dàng  
✅ **Logging** - Lưu log tự động theo serial  
✅ **Tùy chỉnh** - Thêm/xóa step trực tiếp trên UI  

## Kiến trúc

```
UI (Avalonia) → ViewModel → TestEngine → Modules → Result
```

Hệ thống tuân theo MVVM pattern chuẩn cho dễ bảo trì và mở rộng.
