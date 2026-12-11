# Service – Test matrix

Nguồn: code trên `main` tại `1c3894a`, kết quả chạy `317` test (317 passed) lúc 2026-12-09T10:49:30.

Loại test lấy từ `[Trait("Category", ...)]` trong code. Một class được coi là *tham chiếu* Service khi code (bỏ comment) có tên class hoặc interface của Service.

- Số ngoài ngoặc: số phương thức `[Fact]`/`[Theory]` **dùng Service đó trong thân test** (đếm phương thức, không đếm từng dòng `[InlineData]`).
- Số `class:` trong ngoặc: tổng `[Fact]`/`[Theory]` của các class tham chiếu. Class kiểm tra nhiều Service được đếm cho mỗi Service, nên **không cộng dồn được**.
- Test tích hợp gọi qua HTTP không nhắc tên Service nên không được tính ở bảng 1; xem cột coverage ở bảng 2.

## 1. Số test theo Service

| Service | Project | Unit Test | Integration Test | Security Test | Performance Test | Class test tham chiếu (loại: gọi trực tiếp / tổng [Fact]+[Theory] trong class) |
|---|---|---|---|---|---|---|
| `CourseService` | SIMS.Application | 9 (class: 11) | chưa có test | chưa có test | chưa có test | CourseServiceTests (Unit: 7/7)<br>SoftDeleteAndValidationTests (Unit: 2/4) |
| `FacultyService` | SIMS.Application | 5 (class: 11) | chưa có test | chưa có test | chưa có test | FacultyServiceAndPortalAdditionalTests (Unit: 5/11) |
| `StudentService` | SIMS.Application | 9 (class: 11) | chưa có test | chưa có test | chưa có test | SoftDeleteAndValidationTests (Unit: 2/4)<br>StudentServiceTests (Unit: 7/7) |
| `StudentPortalService` | SIMS.Application | 13 (class: 22) | chưa có test | chưa có test | chưa có test | EnrollmentObserverAndRulesTests (Unit: 2/6)<br>FacultyServiceAndPortalAdditionalTests (Unit: 6/11)<br>StudentPortalEnrollmentScenariosTests (Unit: 5/5) |
| `TranscriptService` | SIMS.Application | 4 (class: 8) | chưa có test | chưa có test | chưa có test | GpaCpaDetailedCalculationTests (Unit: 1/3)<br>GpaStrategyTests (Unit: 1/3)<br>TranscriptServiceTests (Unit: 2/2) |
| `AcademicStatisticsService` | SIMS.Application | 8 (class: 8) | chưa có test | chưa có test | chưa có test | StatisticsServiceTests (Unit: 8/8) |
| `GradeImportService` | SIMS.Application | 10 (class: 10) | chưa có test | chưa có test | chưa có test | GradeImportServiceTests (Unit: 10/10) |
| `StudentImportService` | SIMS.Application | 14 (class: 14) | chưa có test | chưa có test | 1 (class: 4) | ImportStudentServiceTests (Unit: 14/14)<br>PerformanceTests (Performance: 1/4) |
| `StudentQueryService` | SIMS.Persistence | 13 (class: 15) | chưa có test | chưa có test | 1 (class: 4) | PagingQueryServiceTests (Unit: 13/15)<br>PerformanceTests (Performance: 1/4) |
| `CourseQueryService` | SIMS.Persistence | 2 (class: 15) | chưa có test | chưa có test | 1 (class: 4) | PagingQueryServiceTests (Unit: 2/15)<br>PerformanceTests (Performance: 1/4) |
| `ExportService` | SIMS.Infrastructure (thêm, ngoài yêu cầu) | 3 (class: 4) | chưa có test | 6 (class: 6) | chưa có test | ExportFormatAndContentTypeTests (Unit: 3/4)<br>ExportSecurityTests (Security: 6/6) |

## 2. Service chưa có Unit hoặc Integration test tham chiếu trực tiếp

Cột *Gọi trực tiếp* = test gọi `.TênPhươngThức(` trên Service. Các cột *Chạy bởi* lấy từ coverage đo riêng cho từng loại test: chỉ cho biết dòng code **được thực thi**, không chứng minh có assert về phương thức đó.

### `CourseService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetAllCoursesAsync` | Unit: CourseServiceTests | có | — | có | — | Integration |
| `GetCourseByIdAsync` | Unit: CourseServiceTests | có | — | — | — | Integration |
| `CreateCourseAsync` | Unit: CourseServiceTests | có | — | — | — | Integration |
| `UpdateCourseAsync` | Unit: CourseServiceTests | có | — | — | — | Integration |
| `DeleteCourseAsync` | Unit: SoftDeleteAndValidationTests | có | — | — | — | Integration |
| `GetDepartmentsAsync` | Unit: CourseServiceTests | có | có | có | — | không (đã chạy) |
| `GetFacultiesAsync` | Unit: CourseServiceTests | có | — | có | — | Integration |

### `FacultyService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetAssignedCoursesAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | có | có | — | không (đã chạy) |
| `GetCourseByIdAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | có | có | — | không (đã chạy) |
| `GetCourseGradesAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | có | — | Integration |
| `UpdateGradesAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | — | — | Integration |
| `CanManageCourseAsync` | — | — | có | có | — | không (đã chạy) |

### `StudentService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetAllStudentsAsync` | Unit: StudentServiceTests | có | — | — | — | Integration |
| `GetStudentByIdAsync` | Unit: StudentServiceTests | có | — | — | — | Integration |
| `CreateStudentAsync` | Unit: StudentServiceTests | có | — | — | — | Integration |
| `UpdateStudentAsync` | Unit: StudentServiceTests | có | — | — | — | Integration |
| `DeleteStudentAsync` | Unit: SoftDeleteAndValidationTests | có | — | — | — | Integration |
| `GetDepartmentsAsync` | Unit: StudentServiceTests | có | có | có | — | không (đã chạy) |

### `StudentPortalService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetStudentEntityByUserIdAsync` | — | có | — | có | — | Integration |
| `GetMyProfileAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | có | — | Integration |
| `GetAvailableCoursesAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | có | — | Integration |
| `EnrollInCourseAsync` | Unit: EnrollmentObserverAndRulesTests, StudentPortalEnrollmentScenariosTests | có | — | — | — | Integration |
| `DropCourseAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | — | — | Integration |
| `GetMyGradesAsync` | Unit: FacultyServiceAndPortalAdditionalTests | có | — | có | — | Integration |

### `TranscriptService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `SetStrategy` | Unit: GpaStrategyTests, TranscriptServiceTests | có | — | — | — | Integration |
| `Calculate` | Unit: GpaCpaDetailedCalculationTests, GpaStrategyTests | có | — | — | — | Integration |
| `CalculateStudentTranscriptAsync` | Unit: TranscriptServiceTests | có | — | — | — | Integration |

### `AcademicStatisticsService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetSemestersAsync` | — | — | có | — | — | không (đã chạy) |
| `GetCourseStatisticsAsync` | Unit: StatisticsServiceTests | có | có | — | — | không (đã chạy) |
| `GetSemesterStatisticsAsync` | Unit: StatisticsServiceTests | có | có | — | — | không (đã chạy) |

### `GradeImportService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `ImportAsync` | Unit: GradeImportServiceTests | có | có | — | — | không (đã chạy) |

### `StudentImportService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `ImportAsync` | Unit: ImportStudentServiceTests; Performance: PerformanceTests | có | có | — | có | không (đã chạy) |

### `StudentQueryService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetPageAsync` | Unit: PagingQueryServiceTests; Performance: PerformanceTests | có | có | có | có | không (đã chạy) |

### `CourseQueryService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `GetPageAsync` | Unit: PagingQueryServiceTests; Performance: PerformanceTests | có | có | có | có | không (đã chạy) |

### `ExportService` — chưa có Integration test trực tiếp

| Phương thức public | Gọi trực tiếp (loại: class) | Chạy bởi Unit | Chạy bởi Integration | Chạy bởi Security | Chạy bởi Performance | Chưa được test ở loại |
|---|---|---|---|---|---|---|
| `ExportStudentsAsync` | Unit: ExportFormatAndContentTypeTests | có | — | có | — | Integration |
| `ExportCoursesAsync` | — | — | — | — | — | Integration |
| `ExportEnrollmentsBySemesterAsync` | — | — | — | — | — | Integration |
| `ExportCourseGradesAsync` | — | — | — | — | — | Integration |
| `ExportFacultyCourseGradesAsync` | Security: ExportSecurityTests | — | — | có | — | Integration |
| `ExportStudentGradesAsync` | Unit: ExportFormatAndContentTypeTests; Security: ExportSecurityTests | có | — | có | — | Integration |
| `ExportStudentEnrollmentsAsync` | Security: ExportSecurityTests | — | — | có | — | Integration |

## 3. Phương thức public không được test nào chạy tới

- `ExportService.ExportCoursesAsync`
- `ExportService.ExportEnrollmentsBySemesterAsync`
- `ExportService.ExportCourseGradesAsync`

## 4. Phương thức public không được Unit test chạy tới

- `FacultyService.CanManageCourseAsync`
- `AcademicStatisticsService.GetSemestersAsync`
- `ExportService.ExportCoursesAsync`
- `ExportService.ExportEnrollmentsBySemesterAsync`
- `ExportService.ExportCourseGradesAsync`
- `ExportService.ExportFacultyCourseGradesAsync`
- `ExportService.ExportStudentEnrollmentsAsync`

## 5. Lưu ý về coverage

Cấu hình cũ loại trừ `CompilerGeneratedAttribute`, làm thân các phương thức `async` biến mất khỏi báo cáo. `coverlet.runsettings` đã được sửa ngày 2026-12-09 (bỏ thuộc tính này, loại `**/Program.cs` theo file để giữ đúng chủ ý ban đầu); thay đổi **chưa commit**.

| Cấu hình (cùng 317 test trên `main`) | Dòng được chạy / tổng | Line coverage | Branch coverage |
|---|---|---|---|
| Cũ (không dùng nữa) | 674 / 700 | 96,3% | 86,4% |
| **Mới** | **2472 / 3134** | **78,9%** | **65,5%** |

Trong cấu hình mới: file `.cs` 77,7% dòng (2101/2705), view `.cshtml` 86,5% (371/429).

Bảng 2–4 đo bằng cấu hình cũ bỏ `CompilerGeneratedAttribute` (còn tính cả `Program.cs`); số liệu theo phương thức của các Service không bị ảnh hưởng bởi `Program.cs`.

## 6. Không tính là Service

`UserFactory`, `CsvParser`, `GradeSummaryCalculator`, `EnrollmentSubject`, các observer và grading strategy nằm trong `SIMS.Application/Services` nhưng không phải lớp `*Service`. Hai lớp `Repository*QueryService` chỉ có trong phần chưa commit của `feature/csv-storage`, không thuộc `main`.
