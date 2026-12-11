# Ảnh minh chứng (screens/final)

Chụp bằng Playwright điều khiển Microsoft Edge; ảnh là cửa sổ thật (có thanh địa chỉ), rộng 1440 px. Ảnh `*-full.png` là toàn trang khi trang cao hơn cửa sổ (không có thanh địa chỉ).

| Mã SV | Màu | Phong cách | Số ảnh |
|---|---|---|---|
| BC00333 | Xanh dương `#1d4ed8` | Navy Pro: thanh bên xanh navy | 6 |
| BC00620 | Xanh lá `#15803d` | Soft Mint: bo tròn dạng viên thuốc | 7 + 1 full |
| BC00698 | Cam `#c2410c` | Sunset Bold: header chuyển màu, góc vuông | 8 |
| BC00688 | Tím `#7e22ce` | Violet Gradient: thanh bên chuyển màu | 8 |

## Điều kiện chụp (chụp lại 2026-12-11, giao diện tiếng Anh)
- Bản app: publish Release của `SIMS_csv` (nhánh `feature/csv-storage`, gồm phần dịch tiếng Anh chưa commit), mỗi mã một bản trong `%USERPROFILE%\sims-runs\<mã>`, chạy bằng `run.ps1`.
- Cổng: BC00333 = 5133, BC00620 = 5162, BC00698 = 5169, BC00688 = 5168. Mỗi mã một DB riêng `SIMSDb_<mã>` (bản sao của `SIMSDb_Evidence`; DB gốc không đổi).
- Ảnh `csv-*.png`: cùng bản app, chạy `-Provider Csv`, tổng 10.111 sinh viên.
- Ảnh import (BC00620) dùng bản sao `students-100.csv` đổi mã thành `EN…` để lần nhập đầu là thật; sau khi chụp, `SIMSDb_BC00620` có thêm 101 sinh viên.
- Ảnh nhập điểm (BC00698) đã cập nhật 2 điểm trong `SIMSDb_BC00698`.

## Giao diện trong ảnh
- Phong cách mỗi người chỉ được ghép vào `site.css` của bản app trong `sims-runs`; mã nguồn không đổi. Bản lưu CSS: `themes/<mã>.css` + `themes/common.css`. BC00333 dùng phong cách có sẵn trong mã nguồn.

## Test run on commit 441d33f (same two images for BC00333, BC00620, BC00698, BC00688)

| File | Size | Source | Taken at |
|---|---|---|---|
| <code>/test-370-terminal.png | 1922x1030 | real console window: dotnet test SIMS.sln with coverlet.runsettings, then ReportGenerator | 2026-12-11 04:10 |
| <code>/coverage-370-html.png | 1920x1350 | ReportGenerator index.html of that run, opened from disk in Edge (no URL port) | 2026-12-11 04:12 |

## BC00688/excel-apostrophe.png (1350x386, 2026-12-11 04:17)

- App: commit 441d33f, http://localhost:5191, temporary database (default seed, 10 students), dropped afterwards.
- Entered through the admin Edit Student page: First name `=1+1` for BA55555 and `@SUM(1)` for BA66666 (stored without an apostrophe).
- Exported with the Students page CSV export (`/Students/Export?format=csv`); the file holds `'=1+1 Thi E` and `'@SUM(1) Khoa`.
- Opened in Microsoft Excel, cell B2 selected; `HasFormula = False`. The ribbon and Office message bars are cropped off.


## BC00688/excel-xlsx-text.png (970x342, 2026-12-11 07:50)

- App: commit 441d33f (fresh publish from SIMS_main), http://localhost:5168, purple theme, English UI, temporary database `SIMSDb_TmpXlsx688` (default seed, 10 students), dropped afterwards.
- Names entered through the admin Edit Student page (First name + Last name `Demo`): SE11111 `=1+1 Demo`, SE22222 `+SUM(A1:A2) Demo`, SE33333 `-2+3 Demo`, SE44444 `@SUM(1,1) Demo`.
- Button used: Students page, export menu, "Export Excel file (.xlsx)". Downloaded `Students_20261211_074843.xlsx`.
- Opened read-only in Microsoft Excel, cell B10 selected: the formula bar shows `=1+1 Demo`. `HasFormula = False` for all four cells. Columns auto-fitted; title bar and ribbon cropped off.

## Test run with PagingQueryServiceCsvTests (commit 441d33f + one new test file, not committed)

403 tests passed. Cobertura: line 81.0% (2875/3549), branch 68.7% (1316/1916). ReportGenerator: line 81.0%, branch 68.7% (1303/1896).
Branch coverage moved between 68.5% and 68.7% over three runs of the same code; the numbers above are those of the run in the images.
The `test-370-terminal.png` / `coverage-370-html.png` images are the earlier run; use the 403 images with the new numbers.

| File | Size | Source | Taken at |
|---|---|---|---|
| <code>/test-403-terminal.png | 1922x1030 | real console window: dotnet test SIMS.sln with coverlet.runsettings, then ReportGenerator | 2026-12-11 08:11 |
| <code>/coverage-403-html.png | 1920x1350 | ReportGenerator index.html of that run, opened from disk in headless Edge | 2026-12-11 08:11 |

## BC00333: ảnh bổ sung (11/12/2026)

Chụp bằng Microsoft Edge headless, viewport 1366x768, từ app chạy local (http://localhost:5187) trên database LocalDB mới `SIMS_Shots_Final2`. Ảnh web là toàn trang nên có ảnh cao hơn 768 px; không có thanh địa chỉ. Ảnh không chỉnh sửa. Code lúc chụp: commit bd2e944 cộng bản sửa DEF-004 đến DEF-007 chưa commit (chụp 13:54-14:18; ảnh GitHub Actions là của commit bd2e944).

| Tên file | Mô tả | URL / cửa sổ | Vai trò | Ngày giờ | Trạng thái |
|---|---|---|---|---|---|
| BC00333-login-wrong-password.png | Đăng nhập admin@sims.com với mật khẩu cố ý sai | /Identity/Account/Login | Chưa đăng nhập | 2026-12-11 13:55 | Báo "Invalid login attempt." |
| BC00333-student-create-form.png | Form thêm sinh viên đã điền | /Students/Create | Administrator | 2026-12-11 13:55 | Đạt |
| BC00333-student-create-result.png | Kết quả thêm sinh viên SE90001 | /Students | Administrator | 2026-12-11 13:55 | "Student created successfully!" |
| BC00333-student-edit-form.png | Form sửa sinh viên SE11111 | /Students/Edit/{id} | Administrator | 2026-12-11 13:55 | Đạt |
| BC00333-student-edit-result.png | Kết quả sửa sinh viên | /Students | Administrator | 2026-12-11 13:55 | "Student updated successfully!" |
| BC00333-course-list.png | Danh sách môn học | /Courses | Administrator | 2026-12-11 13:55 | Đạt |
| BC00333-course-create-form.png | Form thêm môn SWE301 | /Courses/Create | Administrator | 2026-12-11 13:55 | Đạt |
| BC00333-course-create-result.png | Kết quả thêm môn | /Courses | Administrator | 2026-12-11 13:55 | "Course created successfully!" |
| BC00333-student-registration-before.png | Trước khi đăng ký môn | /StudentPortal/Registration | Student | 2026-12-11 13:55 | Đạt |
| BC00333-student-registration-after.png | Sau khi đăng ký môn | /StudentPortal/Registration | Student | 2026-12-11 13:55 | "Course registration successful!" |
| BC00333-access-denied.png | Student mở trang của Admin (/Students) | /Identity/Account/AccessDenied | Student | 2026-12-11 13:55 | Bị chặn: Access denied |
| BC00333-coverage-html.png | Trang đầu ReportGenerator: line 84.1% (3031/3601), branch 71% (1366 of 1922) | Evidence/final/coverage-report/index.html (mở file) | Không | 2026-12-11 14:17 | Đạt |
| BC00333-dashboard-admin.png | Dashboard, biểu đồ theo dữ liệu thật | / | Administrator | 2026-12-11 14:17 | Đạt |
| BC00333-dashboard-faculty.png | Dashboard của giảng viên | / | Faculty | 2026-12-11 14:17 | Đạt |
| BC00333-dashboard-student.png | Dashboard của sinh viên | / | Student | 2026-12-11 14:17 | Đạt |
| BC00333-test-terminal.png | Kết quả dotnet test: 417 đạt, 0 trượt | Cửa sổ console | Không | 2026-12-11 | Đạt |
| BC00333-github-actions.png | Lượt chạy GitHub Actions của bd2e944: success | github.com/KiemDe2612/SIMS/actions (xem không đăng nhập) | Không | 2026-12-11 | Đạt |
