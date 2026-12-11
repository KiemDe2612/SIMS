# Contribution & Evidence Matrix — SIMS

Nguồn duy nhất: lịch sử git thật (`git log --all`, tạo ngày 2026-12-05). Chỉ ghi những gì git cho thấy; không suy đoán, không gộp danh tính. Không có commit/sửa code nào được tạo khi lập tài liệu này.

Cách đếm test:
- **Số test chạy thật** = số kết quả trong file TRX khi chạy `dotnet test` ở đúng commit/nhánh (mỗi dòng `[InlineData]` tính là 1). Dùng cho `origin/main` (317 test) và `feature-patterns` (97 test).
- **Đếm tĩnh** = đếm `[Fact]`/`[Theory]` trong file đã commit. Chỉ dùng khi chưa chạy được (ghi rõ trong cột).

---

## 1. Tác giả trên TẤT CẢ các nhánh (43 commit)

| Tên git | Email | Số commit | Ghi chú |
|---|---|---:|---|
| SIMS student | long0776575574@gmail.com | 31 | Toàn bộ ở lịch sử A (xem mục 1.1) |
| KiemDe2612 | long0776575574@gmail.com | 10 | 9 commit do chính KiemDe2612 commit; `090ba2e` (merge PR #1) do "GitHub" commit |
| Claude | noreply@anthropic.com | 2 | `74418cd`, `2f32886` (lịch sử B) |

**Danh tính (đã được người dùng xác nhận ngày 2026-12-05, không phải do git chứng minh):** "SIMS student" và "KiemDe2612" dùng **cùng một email** `long0776575574@gmail.com` và người dùng xác nhận đây là **cùng một người**. Git chỉ cho thấy trùng email; việc coi là một người dựa trên xác nhận này. Các bảng bên dưới vẫn giữ hai tên git tách riêng để bám sát nguồn.

Git **không** chứa tên/email/mã nào của BC00333, BC00620, BC00698, BC00688. Không có commit nào mang các mã này.

### 1.1 Hai lịch sử không liên quan nhau

`git merge-base` giữa hai nhóm không có điểm chung (unrelated histories):

| Lịch sử | Nhánh chứa | Commit | Tác giả |
|---|---|---:|---|
| A | `feature-patterns`, `origin/feature-patterns`, `main` (local, `3e7d51f`), `feature-export`, `origin/feature-export`, `improve-design`, `fix-security`, `ui-redesign` | 31 | SIMS student |
| B | `origin/main` (`1c3894a`) | 12 | KiemDe2612 (10), Claude (2) |

Nhánh `main` **local** (`3e7d51f`, lịch sử A) khác `origin/main` (lịch sử B). Mọi số test của 4 hạng mục WP1–WP4 nằm ở lịch sử B.

---

## 2. Theo từng tác giả

### 2.1 SIMS student — 31 commit, lịch sử A
- Thư mục/file chính (số lượt file thay đổi): `SIMS.Web` 148, `SIMS.Application` 46, `SIMS.Tests` 30, `SIMS.Domain` 16, `SIMS.Persistence` 10, `SIMS.Infrastructure` 8, `.github` 2. (+93 719/−1 178 dòng; phần lớn là commit baseline `84ba57a` nhập mã gốc.)
- Test class được thêm (số test chạy thật tại tip `feature-patterns` `805c518`, trừ khi ghi khác):

| Test class | Số test | Commit thêm |
|---|---:|---|
| StudentPortalServiceEnrollmentTests | 9 | `425d1d8` (5), sửa `e2eb7e0` (→9) |
| CsvRepositoryTests | 10 | `5e3b297` |
| FacultyServiceTests | 11 | `af2aaca` (6), sửa `166a6ae`, `002656c` (→11) |
| StudentServiceTests | 2 | `b73b78d` |
| StudentPortalProfileTests | 2 | `166a6ae` |
| GpaCalculationStrategyTests | 18 (5 Fact + 2 Theory/13 dòng) | `cd59a2e` |
| EnrollmentObserverTests | 5 | `571e48c` |
| UserFactoryTests | 2 | `f231e3b` |
| CachingStudentRepositoryTests | 4 | `dccb3fe` |
| CsvUnitOfWorkTests | 10 | `805c518` |
| GenericRepositoryContractTests | 6 Fact → chạy thành 12 (`EfGenericRepositoryContractTests` 6 + `CsvGenericRepositoryContractTests` 6) | `805c518` |
| SoftDeleteRepositoryTests | 7 | `805c518` |
| WebApplicationIntegrationTests | 5 | `805c518` |
| CsvWriterTests (nhánh `feature-export`) | 15 đếm tĩnh (9 Fact + 1 Theory/5 dòng) | `37a5405` |
| CsvExportServiceTests (nhánh `feature-export`) | 8 đếm tĩnh | `34477f3` |
| UnitTest1 (baseline, đã xóa ở `425d1d8`) | 1 đếm tĩnh | `84ba57a` |

  Tổng chạy thật tại `feature-patterns` tip: **97** test, 14 class. Hai class `feature-export` không nằm trong 97 vì nhánh đó tách riêng.
- Commit tiêu biểu:
  - `84ba57a` Baseline: original SIMS source before design improvements
  - `425d1d8` test: cover enrollment rules
  - `52cdb06` perf: remove N+1 lookup in grades
  - `5e3b297` feat: add CSV repository behind IGenericRepository
  - `e2eb7e0` fix: enforce prerequisite course completion with minimum passing grade
  - `cd59a2e` feat: add GPA calculation strategy pattern
  - `571e48c` feat: add enrollment observer pattern with audit logging
  - `dccb3fe` feat: add caching decorator for student repository
  - `35a6e7d` feat: add GitHub Actions test workflow
  - `37a5405` feat: add CSV writer with RFC 4180 quoting and injection protection
  - `805c518` feat: add configurable CSV storage with factory, soft delete and tests (2026-11-30)

### 2.2 KiemDe2612 — 10 commit, lịch sử B
- Thư mục/file chính: `SIMS.Web` 131, `SIMS.Tests` 59, `SIMS.Application` 46, `Docs` 28, `SIMS.Persistence` 19, `SIMS.Domain` 17, `scripts` 4, `.github` 2. (+100 398/−240 dòng, trong đó `5e66cd9` Initial commit là +88 856.)
- Test class được thêm (số test chạy thật tại `origin/main` tip):

| Commit | Test class (số test) | Tổng |
|---|---|---:|
| `5e66cd9` Initial | UnitTest1 (1) | 1 |
| `3175c50` architecture/patterns/export/tests | ApplicationDbContextIntegrationTests 3, CachingStudentRepositoryTests 3, CourseServiceTests 7, CsvInjectionTests 10, DomainEntitiesTests 7, EnrollmentObserverAndRulesTests 6, ExportFormatAndContentTypeTests 4, ExportSecurityTests 6, FacultyServiceAndPortalAdditionalTests 11, GpaCpaDetailedCalculationTests 3, GpaStrategyTests 3, SoftDeleteAndValidationTests 4, StudentPortalEnrollmentScenariosTests 5, StudentServiceTests 7, TranscriptServiceTests 2, UserFactoryTests 2 | 83 |
| `95d5d6e` WP4 | AntiForgerySecurityTests 4, AuthorizationMatrixTests 36, CsvExportInjectionIntegrationTests 1, FacultyOwnershipSecurityTests 4, InMemoryRepositoryTests 8 | 53 |
| `e35752b` WP1 | ImportCsvParserTests 9, ImportIntegrationTests 5, ImportStudentServiceTests 25, LargeDatasetSeederTests 4 | 43 |
| `4077d04` WP2 | PagingIntegrationTests 5, PagingQueryServiceTests 20, PagingRequestTests 17, PerformanceTests 4 | 46 |
| `df4e473` WP3 | GradeImportServiceTests 14, GradingIntegrationTests 10, GradingStrategyTests 39, StatisticsServiceTests 8, StatisticsSummaryTests 14 | 85 |
| `c8df14a` WP5 | không thêm class mới; chỉ sửa test sẵn có (17 file test, docs, scripts) | 0 |

  Cộng các lượng test theo commit thêm đầu tiên (kể cả `74418cd` của Claude, 6) = 1 + 83 + 6 + 53 + 43 + 46 + 85 = **317**, khớp tổng chạy thật `origin/main`.
- Commit tiêu biểu:
  - `5e66cd9` Quản lý sinh viên - Initial commit
  - `3175c50` feat: upgrade SIMS architecture with design patterns, export subsystem, comprehensive tests and documentation
  - `8d1ed46` docs: add before/after code screenshots for the UI changes
  - `95d5d6e` test: add security tests, in-house test tools and coverage setup (WP4)
  - `e35752b` feat: import students from CSV and generate a large data set (WP1)
  - `4077d04` perf: server-side paging, search and sorting for students and courses (WP2)
  - `df4e473` feat: grade statistics, letter-grade strategy and grade import (WP3)
  - `c8df14a` docs: test evidence generator, test categories, README and demo script (WP5)
  - `1c3894a` Merge branch 'claude/sims-ui-ux-improvement-06loql': WP0-WP5

  Thời điểm commit của các WP: 2026-11-27 11:55 → 12:18 (UTC), tất cả cùng một danh tính; git ghi giờ commit, không ghi giờ viết code.

### 2.3 Claude (noreply@anthropic.com) — 2 commit, lịch sử B
- `2f32886` Cải thiện giao diện UI/UX cho SIMS.Web (chỉ View và CSS): `SIMS.Web` 17 file, `Docs` 2 file, +2 010/−1 079.
- `74418cd` test: add shared integration-test infrastructure (TestAuthHandler, CreateClientAs, SimsWebApplicationFactory): `SIMS.Tests` 5, `SIMS.Web` 1; thêm `RoleAccessIntegrationTests` (6 test).
- Có trailer `Co-Authored-By` trong 7 commit: `74418cd`, `2f32886` (author Claude) và `5e3b297`, `52cdb06`, `be7f9ee`, `b695dec`, `425d1d8` (author SIMS student).

---

## 3. Ma trận chính (theo bằng chứng git)

"Thành viên" ở đây là **danh tính git** (không phải mã BC). Mức xác minh: *Khớp git* = có commit, file và test trong git đúng như ghi; *Khớp một phần* = có commit nhưng thiếu một yếu tố (ví dụ không cho biết ai làm, hoặc số test lệch); *Git không cho thấy* = không có commit nào.

| Thành viên | Chức năng | File nguồn | Commit hash | Test class | Số test | Bằng chứng | Mức xác minh |
|---|---|---|---|---|---:|---|---|
| KiemDe2612 | WP1: Import CSV sinh viên + sinh dữ liệu lớn (seed) | `SIMS.Application` (4 file), `SIMS.Persistence` (LargeDatasetSeeder), `SIMS.Web` (5), `scripts` | `e35752b` | ImportCsvParserTests, ImportIntegrationTests, ImportStudentServiceTests, LargeDatasetSeederTests | 43 | `git show e35752b`; TRX origin/main | Khớp git |
| KiemDe2612 | WP2: Phân trang, tìm kiếm, sắp xếp, hiệu năng phía server | `SIMS.Application` (2), `SIMS.Persistence` (7), `SIMS.Web` (7) | `4077d04` | PagingIntegrationTests, PagingQueryServiceTests, PagingRequestTests, PerformanceTests | 46 | `git show 4077d04`; TRX | Khớp git |
| KiemDe2612 | WP3: Thống kê điểm, chiến lược xếp loại chữ, import điểm | `SIMS.Application` (10), `SIMS.Domain` (1), `SIMS.Web` (11) | `df4e473` | GradeImportServiceTests, GradingIntegrationTests, GradingStrategyTests, StatisticsServiceTests, StatisticsSummaryTests | 85 | `git show df4e473`; TRX | Khớp git |
| KiemDe2612 | WP4: Test bảo mật, bộ công cụ test, cấu hình coverage, CI | `SIMS.Tests` (9), `.github/workflows/test.yml`, `coverlet.runsettings`, `scripts/coverage.ps1` | `95d5d6e` | AntiForgerySecurityTests, AuthorizationMatrixTests, CsvExportInjectionIntegrationTests, FacultyOwnershipSecurityTests, InMemoryRepositoryTests | 53 | `git show 95d5d6e`; TRX | Khớp git |
| KiemDe2612 | WP5: tài liệu, bộ sinh test evidence | `Docs`, `scripts`, `README`, 17 file test (chỉ sửa) | `c8df14a` | (không thêm class) | 0 | `git show --stat c8df14a` | Khớp git |
| KiemDe2612 | Nâng cấp kiến trúc: pattern, export, test nền | `SIMS.Application` 17, `SIMS.Infrastructure` 6, `SIMS.Persistence` 3, `SIMS.Tests` 17, `.github/workflows/test.yml` | `3175c50` | 16 class (xem 2.2) | 83 | `git show 3175c50`; TRX | Khớp git |
| Claude | Hạ tầng test tích hợp (TestAuthHandler, SimsWebApplicationFactory) | `SIMS.Tests` 5, `SIMS.Web` 1 | `74418cd` | RoleAccessIntegrationTests | 6 | `git show 74418cd` | Khớp git |
| Claude | UI/UX (View, CSS) | `SIMS.Web` 17 | `2f32886` | — | 0 | `git show 2f32886` | Khớp git |
| SIMS student | Cải thiện thiết kế: dictionary/HashSet, N+1, hằng số, test enrollment | `SIMS.Application`, `SIMS.Tests` | `425d1d8`, `b695dec`, `be7f9ee`, `52cdb06` | StudentPortalServiceEnrollmentTests | 9 | `git show` các hash trên; TRX feature-patterns | Khớp git |
| SIMS student | CsvRepository sau `IGenericRepository` | `SIMS.Infrastructure` | `5e3b297` | CsvRepositoryTests | 10 | `git show 5e3b297`; TRX feature-patterns | Khớp git |
| SIMS student | Sửa lỗi phân quyền, prerequisite, soft delete, validate điểm | `SIMS.Application`, `SIMS.Tests` | `af2aaca`, `e2eb7e0`, `b73b78d`, `166a6ae`, `002656c`, `1c0746c` | FacultyServiceTests, StudentServiceTests, StudentPortalProfileTests | 11 + 2 + 2 | `git show` từng hash; TRX | Khớp git |
| SIMS student | Design patterns: Strategy, Observer, Factory, Decorator | `SIMS.Application`, `SIMS.Infrastructure` | `cd59a2e`, `571e48c`, `f231e3b`, `dccb3fe` (+ `c412ec8`, `7f107bb`, `a44ef51`, `ecb0994`) | GpaCalculationStrategyTests, EnrollmentObserverTests, UserFactoryTests, CachingStudentRepositoryTests | 18 + 5 + 2 + 4 | `git show` từng hash; TRX | Khớp git |
| SIMS student | CI: GitHub Actions | `.github/workflows/test.yml` | `35a6e7d`, `879103f` | — | 0 | `git show --name-status 35a6e7d` | Khớp git |
| SIMS student | Xuất CSV (nhánh `feature-export`) | `SIMS.Infrastructure`, controllers, views | `37a5405`, `34477f3`, `c47e41c`, `21efceb`, `9d3405c` | CsvWriterTests, CsvExportServiceTests | 15 + 8 (đếm tĩnh) | `git show` từng hash | Khớp một phần (nhánh chưa vào `origin/main`; chưa chạy test) |
| SIMS student | CSV storage cấu hình được: factory, soft delete, UoW | `SIMS.Infrastructure`, `SIMS.Web` | `805c518` (2026-11-30) | CsvUnitOfWorkTests 10, GenericRepositoryContractTests (chạy 12), SoftDeleteRepositoryTests 7, WebApplicationIntegrationTests 5 | 34 | TRX feature-patterns (97 tổng) | Khớp một phần (chỉ ở lịch sử A, chưa vào `origin/main`) |

---

## 4. Đối chiếu với bảng đóng góp trong báo cáo

Báo cáo ghi 4 thành viên và test (tổng 317 = 46 + 43 + 85 + 67 + 76). Git **không** chứa mã BC nào, nên phần "ai làm" không kiểm chứng được cho bất kỳ dòng nào; phần "chức năng" và "số test" kiểm chứng được qua commit.

| Dòng trong báo cáo | Báo cáo ghi | Git cho thấy | Mức xác minh |
|---|---|---|---|
| BC00333 — Paging, Search, Performance | 46 test | `4077d04` (WP2): 46 test, tác giả KiemDe2612. Số test và chức năng khớp; không có dấu hiệu nào gắn commit với BC00333. | Khớp một phần |
| BC00620 — CSV Import, Seed Data | 43 test | `e35752b` (WP1): 43 test, tác giả KiemDe2612. Số test và chức năng khớp; không gắn được với BC00620. | Khớp một phần |
| BC00698 — Grading, Statistics | 85 test | `df4e473` (WP3): 85 test, tác giả KiemDe2612. Số test và chức năng khớp; không gắn được với BC00698. | Khớp một phần |
| BC00688 — Security, CI | 67 test | `95d5d6e` (WP4): **53** test, tác giả KiemDe2612; CI nằm ở `.github/workflows/test.yml` (thêm ở `3175c50`, sửa ở `95d5d6e`). Chênh **14** test so với báo cáo; không gắn được với BC00688. | Khớp một phần (số test lệch 14) |
| Phần còn lại, code chung | 76 test | `5e66cd9` (1) + `3175c50` (83) + `74418cd` (6) = **90** test. Chênh **14** (báo cáo ít hơn git). | Khớp một phần (số test lệch 14) |

Ghi chú về số lệch: 53 + 90 = 143 và 67 + 76 = 143, tức tổng của hai dòng này khớp, chỉ khác cách chia 14 test giữa hai dòng. Git không cho biết lý do nên tài liệu này không đoán. Tổng 317 khớp tổng chạy thật của `origin/main`.

Bốn commit WP1–WP4 cùng một tác giả git (KiemDe2612), trong khoảng 11:55–12:18 UTC ngày 2026-11-27. Nếu báo cáo muốn chứng minh mỗi người làm riêng một hạng mục, git hiện chỉ chứng minh được "hạng mục tồn tại", chưa chứng minh được "người nào làm". Dòng nào cũng nên bổ sung bằng chứng ngoài git (ví dụ PR có người review, issue, hoặc lịch sử nhánh cá nhân) nếu có.

---

## 5. Công việc chung, commit không rõ tác giả, và phần "chưa có"

### 5.1 Công việc chung (không gắn được cho một hạng mục WP)
- `3175c50` (83 test, 16 class, 72 file): nâng cấp kiến trúc, pattern, export, test nền.
- `74418cd` (6 test): hạ tầng test tích hợp, tác giả Claude.
- `c8df14a`: chỉ sửa các test sẵn có, thêm tài liệu và script (WP5).
- `8d1ed46`: ảnh chụp before/after cho thay đổi UI.

### 5.2 Commit không rõ tác giả cá nhân
- `84ba57a` (SIMS student) và `5e66cd9` (KiemDe2612): nhập mã gốc, không có lịch sử trước đó (`84ba57a`: 139 file, +88 481 dòng; `5e66cd9`: 138 file, +88 856 dòng).
- `2f32886`, `74418cd`: tác giả "Claude" (noreply@anthropic.com), không phải thành viên nhóm.
- `1c3894a` (merge) và `090ba2e` (merge PR #1, committer là "GitHub"): không có thay đổi riêng (0 file).
- "SIMS student" / "KiemDe2612": người dùng xác nhận là cùng một người (xem mục 1).

### 5.3 Phần thuộc `feature/csv-storage` — "chưa có"
- Nhánh `feature/csv-storage` trỏ thẳng `1c3894a` (= `origin/main`), **không có commit riêng**.
- Toàn bộ công việc CsvRepository/CsvUnitOfWork/SoftDeleteRepository/CsvDataSeeder/Program.cs switch/benchmark/test trong thư mục `SIMS_csv` hiện **chưa commit** (kết quả cục bộ ngày 2026-12-09: 370 test chạy xanh; coverage dòng 78,2%, nhánh 64,6% theo cấu hình đã sửa để tính cả phương thức `async`). Vì chưa có trong git nên toàn bộ phần này ghi là **chưa có** trong ma trận; không tính vào bất kỳ tác giả nào.
- Bản CSV repository đã commit nằm ở lịch sử A (`5e3b297`, `805c518`), **chưa** nằm trên `origin/main`.
- Lưu ý: "CSV Import" của WP1 (`e35752b`) là nhập sinh viên từ file CSV, khác với "CSV storage" (lưu dữ liệu bằng CSV).

### 5.4 Việc cần bạn xác nhận
1. ~~"SIMS student" và "KiemDe2612" có phải cùng một người không?~~ Đã xác nhận: cùng một người. Hệ quả: 41 commit (31 + 10) thuộc một người; 4 mã BC vẫn không tách được từ git.
2. Có nguồn ngoài git (PR, issue, chat) để gắn BC00333/BC00620/BC00698/BC00688 vào các commit WP1–WP4 không?
