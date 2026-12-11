# INDEX ảnh bằng chứng (Docs/Asm2/evidence/screens)

Chụp lại ngày 2026-12-11 với giao diện tiếng Anh, bằng Playwright (Microsoft Edge) trên máy `DESKTOP-VK20LMR`. Riêng ảnh 31, 32 giữ nguyên bản ngày 2026-12-05.

## Điều kiện chụp

- Bản app: publish Release của `SIMS_csv` (nhánh `feature/csv-storage`, gồm phần dịch tiếng Anh chưa commit), chế độ SQL, `http://localhost:5187`, môi trường Production, màu xanh navy `#1d4ed8` có sẵn trong mã nguồn.
- Cơ sở dữ liệu: bản sao tạm của `SIMSDb_Evidence` trên `(localdb)\MSSQLLocalDB` (10.111 sinh viên, 505 môn). Bản sao đã xóa sau khi chụp, DB gốc không đổi.
- Ảnh import dùng bản sao `students-100.csv` đổi mã thành `EN…` để lần nhập đầu là thật; vì vậy ảnh 23 hiện 10.212 sinh viên.
- Tài khoản: `admin@sims.com`, `faculty@sims.com`, `student@sims.com` (tài khoản mẫu).
- Chuỗi kết nối truyền qua biến môi trường kèm `Command Timeout=180` (không sửa `appsettings.json`).
- Ảnh 26–30 giữ nguyên nội dung kết quả test ngày 2026-12-05, chỉ vẽ lại dòng ghi chú phía trên sang tiếng Anh.

## Danh sách ảnh

| Tệp | Nội dung | URL | Ngày giờ chụp |
|---|---|---|---|
| `01-login-page.png` | Trang đăng nhập (trước khi đăng nhập) | `http://localhost:5187/Identity/Account/Login` | 2026-12-11 03:01:00 |
| `02-admin-dashboard.png` | Admin sau khi đăng nhập: trang tổng quan | `http://localhost:5187/` | 2026-12-11 03:01:04 |
| `03-students-page-1.png` | Admin: danh sách sinh viên, trang 1 (bộ dữ liệu lớn) | `http://localhost:5187/Students` | 2026-12-11 03:01:06 |
| `04-students-middle-page.png` | Admin: danh sách sinh viên, trang giữa (trang 250/501) | `http://localhost:5187/Students?page=250` | 2026-12-11 03:01:34 |
| `05-students-page-2.png` | Admin: danh sách sinh viên, trang 2 (dòng "Showing x–y of N") | `http://localhost:5187/Students?page=2` | 2026-12-11 03:01:37 |
| `06-students-search.png` | Admin: tìm kiếm sinh viên với từ khóa "LD0000" | `http://localhost:5187/Students?q=LD0000&departmentId=&sort=id` | 2026-12-11 03:01:40 |
| `07-students-sorted.png` | Admin: danh sách sinh viên sắp xếp theo "Date of birth (newest first)" | `http://localhost:5187/Students?sort=dob_desc` | 2026-12-11 03:01:52 |
| `08-import-before.png` | Admin: trang Nhập sinh viên từ CSV, trước khi tải tệp | `http://localhost:5187/Students/Import` | 2026-12-11 03:01:55 |
| `09-import-after-first.png` | Admin: sau khi nhập students-100.csv lần 1 | `http://localhost:5187/Students/Import` | 2026-12-11 03:01:58 |
| `10-import-after-second.png` | Admin: nhập lại cùng tệp students-100.csv lần 2 (phải bị bỏ qua) | `http://localhost:5187/Students/Import` | 2026-12-11 03:02:02 |
| `10b-import-after-second-top.png` | Admin: nhập lại students-100.csv (lần 3 tính từ đầu), chỉ phần đầu trang: Total rows 100, Imported 0, Skipped 100 (ảnh 10 là toàn trang rất dài, chụp ở lần 2) | `http://localhost:5187/Students/Import` | 2026-12-11 03:02:04 |
| `11-import-broken-rows.png` | Admin: nhập tệp có dòng lỗi (ngày sai, mã khoa không tồn tại): hiển thị số dòng và thông báo | `http://localhost:5187/Students/Import` | 2026-12-11 03:02:08 |
| `12-reports-index.png` | Admin: Báo cáo điểm (danh sách môn) | `http://localhost:5187/Reports` | 2026-12-11 03:02:12 |
| `12b-reports-index-top.png` | Admin: Báo cáo điểm, chỉ phần đầu trang (ảnh 12 là toàn trang rất dài) | `http://localhost:5187/Reports` | 2026-12-11 03:02:14 |
| `13-reports-semester-spring-2026.png` | Admin: Báo cáo > xếp hạng học kỳ Spring 2026 (thống kê, phân bố điểm, top sinh viên, chọn thang điểm) | `http://localhost:5187/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd` | 2026-12-11 03:02:32 |
| `14-reports-semester-scale-2.png` | Admin: xếp hạng học kỳ Spring 2026 với thang "Letter Grade Scale (A–F, 4.0 equivalent)" | `http://localhost:5187/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd&scale=LetterGradeStrategy` | 2026-12-11 03:02:43 |
| `15-reports-course-statistics.png` | Admin: thống kê điểm của một môn học | `http://localhost:5187/Reports/Course/02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 2026-12-11 03:02:45 |
| `16-faculty-courses.png` | Faculty: danh sách môn được phân công | `http://localhost:5187/Faculty` | 2026-12-11 03:02:49 |
| `17-faculty-other-course-denied.png` | Faculty mở môn không thuộc mình (id 02e4e247-52f3-4270-bdb2-51eed5dbd1e3): kết quả HTTP 200 | `http://localhost:5187/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FCourseGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 2026-12-11 03:02:51 |
| `18-faculty-other-course-import-denied.png` | Faculty mở trang nhập điểm của môn không thuộc mình: HTTP 200 | `http://localhost:5187/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FImportGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 2026-12-11 03:02:54 |
| `19-faculty-own-course-grades.png` | Faculty: bảng điểm môn mình phụ trách | `http://localhost:5187/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 2026-12-11 03:03:21 |
| `19b-faculty-own-course-grades-top.png` | Faculty: bảng điểm môn mình phụ trách, chỉ phần đầu trang (ảnh 19 là toàn trang, hơn 230.000 px vì môn có 3.338 sinh viên) | `http://localhost:5187/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 2026-12-11 03:03:07 |
| `20-faculty-import-grades-before.png` | Faculty: trang nhập điểm từ CSV (trước khi tải tệp) | `http://localhost:5187/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 2026-12-11 03:02:59 |
| `21-faculty-import-grades-with-error.png` | Faculty: nhập điểm với một dòng điểm 11 (dòng lỗi được báo, dòng hợp lệ được lưu) | `http://localhost:5187/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 2026-12-11 03:03:03 |
| `22-faculty-students-denied.png` | Faculty mở trang Students của admin: HTTP 200 | `http://localhost:5187/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 2026-12-11 03:02:57 |
| `23-student-dashboard.png` | Student sau khi đăng nhập | `http://localhost:5187/` | 2026-12-11 03:03:26 |
| `24-student-students-denied.png` | Student mở trang admin /Students: HTTP 200 | `http://localhost:5187/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 2026-12-11 03:03:28 |
| `25-student-reports-denied.png` | Student mở /Reports/Semester: HTTP 200 | `http://localhost:5187/Identity/Account/AccessDenied?ReturnUrl=%2FReports%2FSemester` | 2026-12-11 03:03:31 |
| `26-terminal-dotnet-test-summary.png` | Dòng tổng kết dotnet test toàn solution: 317 passed | `(render từ tệp văn bản)` | 2026-12-11 03:04:37 |
| `27-terminal-test-security.png` | Tổng kết test lọc Category=Security (thay cho Test Explorer) | `(render từ tệp văn bản)` | 2026-12-11 03:04:37 |
| `28-terminal-test-import.png` | Tổng kết test lọc "Import" (thay cho Test Explorer) | `(render từ tệp văn bản)` | 2026-12-11 03:04:37 |
| `29-terminal-test-grading-statistics.png` | Tổng kết test lọc "Grading"/"Statistics" (thay cho Test Explorer) | `(render từ tệp văn bản)` | 2026-12-11 03:04:37 |
| `30-terminal-coverage-summary.png` | Tóm tắt độ phủ mã (ReportGenerator) sau khi chạy lại với --settings coverlet.runsettings: line 96.2%, branch 87.3% (dựng lại từ Summary.txt) | `(render từ tệp văn bản)` | 2026-12-11 03:04:37 |
| `31-coverage-report-html.png` | Báo cáo coverage HTML do ReportGenerator tạo lại (trang index.html), chụp thật từ trình duyệt | `file:///Docs/Asm2/evidence/coverage/index.html` | 2026-12-05 14:40:12 |
| `32-github-actions.png` | Trang Actions của repo KiemDe2612/SIMS (xem không cần đăng nhập vì repo công khai): workflow SIMS .NET Test & Coverage, 6 lần chạy đều thành công; #5 và #6 là commit b654e10 và 805c518 trên feature-patterns | `https://github.com/KiemDe2612/SIMS/actions` | 2026-12-05 14:40:24 |

## Ghi chú về từng ảnh

- `10`, `12`, `19` là ảnh toàn trang rất dài (10.479 px, 30.150 px, 230.883 px; ảnh 19 nặng khoảng 14 MB). Dùng thêm `10b`, `12b`, `19b` là ảnh chỉ phần đầu trang để chèn vào báo cáo.
- `10b` được chụp ở lần nhập thứ 3 của cùng tệp, kết quả giống ảnh 10 (0 nhập, 100 bỏ qua).
- `17`, `18`, `22`, `24`, `25`: hệ thống chuyển sang `/Identity/Account/AccessDenied` (trang từ chối truy cập, HTTP 200 của trang đó). Ảnh không chứa thanh địa chỉ nên URL ghi trong bảng.
- `26` đến `30` **không phải ảnh chụp cửa sổ terminal gốc**: là ảnh dựng lại nội dung thật của các tệp `dotnet-test-output.txt`, `dotnet-test-filter-*.txt` và `coverage/Summary.txt`, có dòng ghi chú ngay trên ảnh.
- Dòng tổng kết thật: toàn solution `Passed! Failed: 0, Passed: 317, Total: 317`; Category=Security 61; lọc Import 56; lọc Grading/Statistics 71.

## Coverage: hai lần chạy cho hai số khác nhau

- Lần 1 (`dotnet-test-output.txt`, không dùng runsettings): line 43.4%, branch 65.4%, 5 assembly. Số này tính cả mã sinh tự động và migration.
- Lần 2 (`dotnet-test-output-runsettings.txt`, đúng như GitHub Actions: `--settings coverlet.runsettings`): line 96.2% (674/700), branch 87.3% (187/214), 4 assembly (Application, Infrastructure, Persistence, Web). `coverlet.runsettings` loại `[SIMS.Tests]*`, các tệp `Migrations/*.cs` và các lớp có thuộc tính GeneratedCode/CompilerGenerated/ExcludeFromCodeCoverage. Ảnh 30, 31 và thư mục `coverage/` dùng số của lần 2.

## Việc không làm được hoặc làm khác yêu cầu

- **Ảnh terminal gốc (bước 4):** không có công cụ lưu ảnh chụp cửa sổ terminal thành tệp, nên dùng ảnh dựng lại `26`. Nếu giảng viên cần ảnh terminal gốc, hãy tự chạy `dotnet test SIMS.sln` rồi chụp màn hình.
- **Test Explorer (Visual Studio):** không chụp được. Thay bằng `27`, `28`, `29` (kết quả `dotnet test --filter`).
- **Ô bảng tính bắt đầu bằng dấu nháy đơn (chống CSV injection):** chưa chụp. Cần mở tệp xuất trong Excel và cần có bản ghi bắt đầu bằng `=`, `+`, `-`, `@`; chưa tạo dữ liệu như vậy.
- **Sơ đồ lớp, use case, package:** không thuộc phạm vi ảnh chụp ứng dụng. Có sẵn mã nguồn sơ đồ trong `Docs/diagrams/*.puml` nhưng chưa dựng thành ảnh.
