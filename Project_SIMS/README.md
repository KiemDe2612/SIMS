# Hệ thống Quản lý Sinh viên (Student Information Management System - SIMS)

Dự án này là hệ thống quản lý sinh viên được xây dựng dựa trên kiến trúc **Clean Architecture** (Onion Architecture) sử dụng ASP.NET Core MVC 8, Entity Framework Core và SQL Server.

---

## 🛠 Yêu cầu hệ thống (Prerequisites)
1. **.NET 8 SDK**: Bắt buộc để biên dịch và chạy dự án ([dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)).
2. **SQL Server**: SQL Server Developer, Express Edition hoặc LocalDB.
3. **IDE**: Visual Studio 2022 (khuyên dùng), JetBrains Rider hoặc Visual Studio Code.

---

## 🚀 Hướng dẫn Cài đặt & Khởi chạy (Setup Guide)

### Bước 1: Cấu hình chuỗi kết nối Database (Connection String)
Trong file `SIMS.Web/appsettings.json`, chuỗi kết nối hiện đang để giá trị mẫu:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SIMSDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```
*Tùy chỉnh theo môi trường máy cá nhân:*
- **Nếu dùng LocalDB:**  
  `Server=(localdb)\\mssqllocaldb;Database=SIMSDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
- **Nếu dùng tài khoản SQL Server Authentication (`sa`):**  
  `Server=localhost;Database=SIMSDb;User Id=sa;Password=MatKhauCuaBan;TrustServerCertificate=True`

### Bước 2: Build & Chạy ứng dụng
Hệ thống tích hợp sẵn cơ chế **Auto Migration & Seeding** trong `DbInitializer.cs`. Khi ứng dụng khởi chạy lần đầu, cơ sở dữ liệu và dữ liệu mẫu sẽ được tạo tự động.

**Chạy bằng Visual Studio 2022:**
1. Mở file `SIMS.sln`.
2. Đặt `SIMS.Web` làm **Startup Project**.
3. Nhấn **F5** (hoặc Ctrl+F5) để khởi chạy.

**Chạy bằng Terminal (CLI):**
```bash
dotnet restore Project_SIMS/SIMS.sln
dotnet build Project_SIMS/SIMS.sln
cd Project_SIMS/SIMS.Web
dotnet run
```
Truy cập ứng dụng tại địa chỉ hiển thị trên console (mặc định: `https://localhost:5001` hoặc `http://localhost:5000`).

---

## 🧪 Kiểm thử Tự động (Automated Testing)

[![SIMS .NET Test & Coverage](https://github.com/KiemDe2612/SIMS/actions/workflows/test.yml/badge.svg)](https://github.com/KiemDe2612/SIMS/actions/workflows/test.yml)

Bộ kiểm thử dùng xUnit, Moq, FluentAssertions, SQLite In-Memory và `WebApplicationFactory` (chạy ứng dụng thật với tài khoản giả theo vai trò).
Mỗi lớp test có `[Trait("Category", "...")]`: `Unit`, `Integration`, `Security`, `Performance`.

```bash
# Chạy toàn bộ (từ thư mục Project_SIMS)
dotnet test SIMS.sln

# Chạy theo loại
dotnet test SIMS.sln --filter "Category=Unit"
dotnet test SIMS.sln --filter "Category=Integration"
dotnet test SIMS.sln --filter "Category=Security"
dotnet test SIMS.sln --filter "Category=Performance"

# Độ phủ mã nguồn + báo cáo HTML (cần PowerShell)
./scripts/coverage.ps1

# Chạy test, đo độ phủ và sinh bằng chứng cho báo cáo (cần Python 3)
python scripts/run_tests_with_evidence.py
```

Lệnh cuối ghi vào `Docs/Asm2/evidence/`: `test-cases.md` (bảng test case), `test-summary.md` (tổng số test, pass/fail theo loại, coverage theo assembly),
`defects.md`, `git-history.md` và `performance.md` (thời gian đo thật). Số liệu luôn lấy từ lần chạy gần nhất, không nhập tay.

---

## 📦 Dữ liệu lớn: nhập CSV và sinh dữ liệu mẫu

- **Nhập sinh viên từ CSV** (Administrator): `Sinh viên → Nhập từ CSV`. Cột: `StudentId, FirstName, LastName, Email, DateOfBirth (yyyy-MM-dd), Address, DepartmentCode`.
  Dòng hợp lệ được lưu theo lô 1.000 dòng, dòng lỗi được bỏ qua và liệt kê kèm số dòng. Tệp mẫu 100 dòng: `Docs/Asm2/sample-data/students-100.csv`.
  Tạo tệp 10.000 dòng: `./scripts/generate-sample-csv.ps1 -Rows 10000`. Sinh viên nhập qua CSV chưa có mật khẩu đăng nhập.
- **Nhập điểm từ CSV** (Faculty, môn mình phụ trách): `Môn phụ trách → Nhập điểm → Nhập từ CSV`, cột `StudentId, Grade`.
- **Sinh 10.000 sinh viên, 500 môn, 100.000 đăng ký học phần** (cố định seed 12345, chạy lại không nhân đôi dữ liệu): đặt `Seed:LargeDataset:Enabled` thành `true` trong
  `SIMS.Web/appsettings.json` (hoặc biến môi trường `Seed__LargeDataset__Enabled=true`) rồi chạy ứng dụng. Mã sinh viên bắt đầu bằng `LD`, mã môn bắt đầu bằng `LC`.
- Danh sách sinh viên/môn học phân trang, tìm kiếm và sắp xếp ngay trong cơ sở dữ liệu (chỉ số mới nằm trong migration `AddPerformanceIndexes`; chạy lại ứng dụng để tự áp dụng).
- **Báo cáo điểm** (`Báo cáo điểm` trên menu): thống kê theo môn (trung bình, trung vị, min/max, tỷ lệ đạt, phân bố) cho Faculty/Administrator và xếp hạng GPA theo học kỳ với 3 thang điểm cho Administrator.

---

## 🔑 Thông tin Tài khoản Mẫu (Test Accounts)

| Vai trò (Role) | Email Đăng nhập | Mật khẩu | Chức năng chính |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin@sims.com` | `Admin@123` | Quản lý Sinh viên/Khóa học (CRUD, xóa mềm), Xuất báo cáo CSV/Excel, Xem AuditLog |
| **Faculty** | `faculty@sims.com` | `Faculty@123` | Xem môn được phân công, Nhập điểm sinh viên, Xuất bảng điểm lớp học |
| **Student** | `student@sims.com` | `Student@123` | Đăng ký/hủy học phần (kiểm tra tiên quyết & trần tín chỉ), Xem GPA/CPA, Xuất bảng điểm (CSV/Excel/PDF) |

---

## 📂 Cấu trúc Mã nguồn (Clean Architecture)

- **`SIMS.Domain`**: Lõi nghiệp vụ độc lập, chứa các Entities (`BaseEntity`, `Student`, `Course`, `Faculty`, `Enrollment`, `Department`, `Semester`, `AcademicRecord`, `AuditLog`, `AppUser`), Repository Interfaces (`IGenericRepository<T>`, `IUnitOfWork`), và hằng số (`AppConstants`, `AppRoles`).
- **`SIMS.Application`**: Chứa DTOs, Business Services (`StudentService`, `CourseService`, `FacultyService`, `StudentPortalService`, `TranscriptService`), cùng các interfaces và hiện thực Design Pattern.
- **`SIMS.Infrastructure`**: Hiện thực các dịch vụ hạ tầng & kỹ thuật: `ExportService` hỗ trợ xuất file CSV (kèm chống CSV Injection), Excel (`ClosedXML`), PDF (`QuestPDF`), và Decorator `CachingStudentRepository` (`IMemoryCache`).
- **`SIMS.Persistence`**: Cài đặt Entity Framework Core (`ApplicationDbContext`), `GenericRepository<T>`, `UnitOfWork`, Global Query Filters (xóa mềm), và Migration/Seed data.
- **`SIMS.Web`**: Tầng Presentation ASP.NET Core MVC, Controllers, Razor Views, xác thực Identity và Composition Root (`Program.cs`).
- **`SIMS.Tests`**: Bộ test tự động (unit, integration, security, performance): logic đăng ký môn học, tính GPA/CPA, xuất dữ liệu, import CSV, phân trang, báo cáo điểm, ma trận phân quyền, CSRF và CSV injection.

---

## 📐 Danh sách Design Patterns Triển khai

1. **Strategy Pattern** (`IGpaCalculationStrategy`): Hoán đổi thuật toán tính GPA/CPA giữa thang điểm 10 (`TenPointStrategy`), thang 4.0 (`FourPointStrategy`) và thang chữ A–F (`LetterGradeStrategy`, thêm mới mà không sửa lớp cũ).
2. **Factory Method Pattern** (`IUserFactory`, `UserFactory`): Tách biệt logic khởi tạo `AppUser` theo từng Role khỏi Presentation Controllers.
3. **Decorator Pattern** (`CachingStudentRepository`): Bọc ngoài repository cơ sở, bổ sung cơ chế caching trong bộ nhớ (`IMemoryCache`) mà không sửa đổi repository gốc.
4. **Observer Pattern** (`IEnrollmentSubject`, `IEnrollmentObserver`): Phát sự kiện `EnrollmentCreatedEvent` khi sinh viên đăng ký môn học thành công để tự động ghi `AuditLog` và gửi thông báo.
5. **Observer cho điểm** (`IGradeObserver`, `AuditLogGradeObserver`): ghi AuditLog sau mỗi lần nhập điểm hàng loạt.
6. **Repository & Unit of Work**: Trừu tượng hóa truy cập CSDL và điều phối transaction nhất quán.
