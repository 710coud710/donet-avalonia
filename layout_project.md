# 🎯 1️⃣ Tổng quan MVVM trong hệ thống Test Station

MVVM =

* **Model** → Dữ liệu & cấu trúc test
* **View** → Giao diện (AXAML)
* **ViewModel** → Trung gian giữa UI và Engine
* **Services (Engine)** → Logic test thực tế

---

# 🏗 2️⃣ Cấu trúc thư mục chuẩn cho project Automation Test

Từ project hiện tại của bạn, hãy tổ chức lại như sau:

```
Auto
│
├── Models
│   ├── TestStep.cs
│   ├── TestResult.cs
│   ├── StationConfig.cs
│
├── ViewModels
│   ├── ViewModelBase.cs
│   ├── MainWindowViewModel.cs
│
├── Views
│   ├── MainWindow.axaml
│   ├── MainWindow.axaml.cs
│
├── Services
│   ├── TestEngine.cs
│   ├── ModuleLoader.cs
│   ├── LoggerService.cs
│
├── Modules
│   ├── ITestStep.cs
│   ├── VoltageStep.cs
│   ├── DelayStep.cs
│
├── Config
│   ├── stationA.json
│
├── App.axaml
├── Program.cs
└── Auto.csproj
```

---

# 🧠 3️⃣ Vai trò từng thành phần

---

## 🔹 Models

Chỉ chứa dữ liệu.

Ví dụ:

TestStep:

* Name
* Timeout
* Retry

TestResult:

* Status (Pass/Fail)
* Value
* Message
* StartTime
* EndTime

👉 Không chứa logic.

---

## 🔹 Modules

Mỗi step là một module riêng.

Tất cả implement 1 interface chung:

```
ITestStep
    Execute()
    Name
```

Engine chỉ gọi interface này.

Muốn thêm step → thêm file mới vào Modules.

---

## 🔹 Services (Core Engine)

### TestEngine

* Load config
* Load modules
* Chạy từng step
* Trả về TestResult
* Raise event để ViewModel nhận

Engine KHÔNG phụ thuộc UI.

---

## 🔹 ViewModel (Rất quan trọng)

MainWindowViewModel:

* Có danh sách StepList
* Có CurrentStep
* Có FinalResult
* Có LogText
* Có Command: StartTest

ViewModel:

* Gọi TestEngine
* Nhận event khi step hoàn thành
* Update property
* UI tự cập nhật nhờ binding

👉 Đây là trung tâm điều phối UI.

---

## 🔹 View (AXAML)

Chỉ làm:

* Binding vào ViewModel
* Hiển thị:

  * Danh sách step
  * Log realtime
  * PASS/FAIL lớn

Không viết logic test trong code-behind.

---

# 🔄 4️⃣ Luồng hoạt động chuẩn

```
Operator bấm Start
↓
MainWindowViewModel gọi TestEngine
↓
TestEngine load StationConfig
↓
ModuleLoader tạo danh sách Step
↓
Chạy từng Step
↓
Step trả TestResult
↓
Engine phát event
↓
ViewModel nhận và update
↓
UI cập nhật realtime
```

---

# 🏭 5️⃣ Triển khai project theo từng giai đoạn

---

## Giai đoạn 1 – Xây khung Engine

* Tạo ITestStep
* Tạo 2 module test đơn giản (Delay, RandomPassFail)
* Tạo TestEngine chạy tuần tự

Chưa cần UI phức tạp.

---

## Giai đoạn 2 – Kết nối ViewModel

* Tạo MainWindowViewModel
* Thêm Observable property
* Bind UI vào ViewModel

Test được log realtime.

---

## Giai đoạn 3 – Thêm Config-driven

* Đọc JSON config
* Load module theo tên
* Không hardcode flow

---

## Giai đoạn 4 – Logging & Traceability

* LoggerService
* Lưu file theo Serial
* Thêm Station ID

---

## Giai đoạn 5 – Tách Module ra dạng plug-in (nâng cao)

Có thể load DLL động.

---

# 📌 Nguyên tắc vàng khi làm MVVM cho Test Station

1. View không chứa logic test
2. ViewModel không chứa giao tiếp thiết bị
3. Engine không biết UI
4. Module không biết UI
5. Config quyết định flow

---

# 🎯 Mô hình chuẩn cho Automation Test Tool

```
UI (AXAML)
↓
ViewModel
↓
TestEngine
↓
StepModules
↓
Result
↓
Logger
```

Đây là kiến trúc production-grade.

---

# 🚀 Lời khuyên quan trọng cho hệ thống nhà máy

* Không để TestEngine phụ thuộc Avalonia
* Có thể chuyển sang Console mà vẫn chạy được
* UI chỉ là lớp hiển thị

Như vậy có thể:

* Chạy tool không UI (headless mode)
* Debug bằng console
* Sau này build nhiều station reuse Engine