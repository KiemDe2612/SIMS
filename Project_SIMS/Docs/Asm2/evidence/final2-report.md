# Báo cáo chạy lại bằng chứng (final2) - BC00333

## Phiên bản code

- `git rev-parse --short HEAD`: `bd2e944`
- Có thay đổi chưa commit, nên code được test **không** trùng hoàn toàn với commit trên.
- `git status --short` trước khi chạy có 187 dòng. Các dòng ngoài `Docs/`:

```text
 M SIMS.Application/DTOs/StudentDtos.cs
 M SIMS.Application/Services/StudentService.cs
 M SIMS.Infrastructure/Repositories/CachingStudentRepository.cs
 M SIMS.Infrastructure/Repositories/CsvRepository.cs
 M SIMS.Tests/CsvRepositoryInterruptedWriteTests.cs
 M SIMS.Web/Controllers/HomeController.cs
 M SIMS.Web/Controllers/StudentsController.cs
 M SIMS.Web/Views/Home/Index.cshtml
?? SIMS.Tests/DashboardIntegrationTests.cs
?? SIMS.Tests/StudentEditDeleteIntegrationTests.cs
?? SIMS.Web/Models/RecentEnrollment.cs
```

<details><summary>Toàn bộ git status --short</summary>

```text
 M Docs/Asm2/evidence/defects.md
 M Docs/Asm2/evidence/final/by-area/grading-statistics.xlsx
 M Docs/Asm2/evidence/final/by-area/import-seeding.xlsx
 M Docs/Asm2/evidence/final/by-area/paging-search-performance.xlsx
 M Docs/Asm2/evidence/final/by-area/security-ci.xlsx
 M Docs/Asm2/evidence/final/cov-html.png
 M Docs/Asm2/evidence/final/cov-terminal.png
 M Docs/Asm2/evidence/final/coverage-analysis.md
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_AcademicStatisticsService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_AuditLogEnrollmentObserver.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_AuditLogGradeObserver.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_AvailableCourseDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseGradeDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseGradeUpdateDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseListQuery.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CourseStatistics.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CreateCourseDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CreateStudentDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CreateUserRequest.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_CsvParser.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_EnrollmentCreatedEvent.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_EnrollmentSubject.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_ExportResult.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_FacultyService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_FourPointStrategy.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GpaCalculationResult.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradeBucket.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradeImportService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradeItem.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradeSummary.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradeSummaryCalculator.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_GradesImportedEvent.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_ImportError.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_ImportResult.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_LetterGradeStrategy.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_MyGradeDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_MyProfileDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_NotificationEnrollmentObserver.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_PageRequest.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_PagedResult_1.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_RankedStudent.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_RepositoryCourseQueryService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_RepositoryStudentQueryService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_SemesterOption.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_SemesterStatistics.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentImportRow.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentImportService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentListQuery.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentPortalService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_StudentService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_TenPointStrategy.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_TranscriptService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_UpdateCourseDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_UpdateStudentDto.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Application_UserFactory.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_AcademicRecord.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_AppUser.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_AuditLog.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_BaseEntity.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Course.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Department.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Enrollment.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Faculty.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Semester.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Domain_Student.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_CachingStudentRepository.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_CsvExporter.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_CsvRepositoryFactory.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_CsvRepository_1.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_CsvUnitOfWork.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_ExcelExporter.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_ExportService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_PdfExporter.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_SoftDeleteRepository_1.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Infrastructure_StudentTranscriptItem.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_ApplicationDbContext.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_CourseQueryService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_CsvDataSeeder.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_DbInitializer.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_GenericRepository_1.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_LargeDatasetOptions.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_LargeDatasetSeeder.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_LikePattern.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_StudentQueryService.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Persistence_UnitOfWork.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Areas_Identity_Pages__ViewStart.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_CourseListViewModel.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_CourseReportViewModel.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_CoursesController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_ErrorViewModel.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_FacultyController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_HomeController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_ReportCourseItem.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_ReportsController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_ScaleOption.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_SemesterReportViewModel.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_StudentListViewModel.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_StudentPortalController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_StudentsController.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Courses_Create.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Courses_Edit.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Courses_Index.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Faculty_CourseGrades.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Faculty_ImportGrades.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Faculty_Index.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Home_Index.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Home_Privacy.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Reports_Course.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Reports_Index.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Reports_Semester.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Reports__SummaryCards.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Shared_Error.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Shared__Layout.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Shared__LoginPartial.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Shared__Pager.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_StudentPortal_MyGrades.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_StudentPortal_Profile.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_StudentPortal_Registration.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Students_Create.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Students_Edit.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Students_Import.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views_Students_Index.html
 M Docs/Asm2/evidence/final/coverage-report/SIMS.Web_Views__ViewStart.html
 M Docs/Asm2/evidence/final/coverage-report/Summary.txt
 M Docs/Asm2/evidence/final/coverage-report/index.htm
 M Docs/Asm2/evidence/final/coverage-report/index.html
 M Docs/Asm2/evidence/final/coverage-report/main.js
 M Docs/Asm2/evidence/final/coverage-summary.txt
 M Docs/Asm2/evidence/final/service-test-matrix.md
 M Docs/Asm2/evidence/final/test-cases.md
 M Docs/Asm2/evidence/final/test-cases.xlsx
 M Docs/Asm2/evidence/final/test-summary.md
 M Docs/Asm2/evidence/performance.md
 M Docs/Asm2/evidence/screens/final/BC00333-coverage-html.png
 M Docs/Asm2/evidence/screens/final/BC00333-student-registration-after.png
 M Docs/Asm2/evidence/screens/final/BC00333-student-registration-before.png
 D Docs/Asm2/evidence/screens/final/BC00333/coverage-370-html.png
 D Docs/Asm2/evidence/screens/final/BC00333/coverage-403-html.png
 D Docs/Asm2/evidence/screens/final/BC00333/test-370-terminal.png
 D Docs/Asm2/evidence/screens/final/BC00333/test-403-terminal.png
 M Docs/Asm2/evidence/screens/final/INDEX.md
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-access-denied-student-opens-admin-page.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-course-create-form.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-course-create-result.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-courses.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-student-create-form.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-student-create-result.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-student-edit-form.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-admin-student-edit-result.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-dashboard-admin.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-dashboard-faculty.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-dashboard-student.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-login-wrong-password.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-login.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-student-registration-after-enrol.png
 D Docs/Asm2/evidence/screens/sharp/asm2/BC00333-student-registration.png
 M Docs/Asm2/evidence/screens/sharp/asm2/INDEX.md
 M Docs/Asm2/evidence/support-documentation.md
 M Docs/Asm2/evidence/test-cases.md
 M Docs/Asm2/evidence/test-summary.md
 M SIMS.Application/DTOs/StudentDtos.cs
 M SIMS.Application/Services/StudentService.cs
 M SIMS.Infrastructure/Repositories/CachingStudentRepository.cs
 M SIMS.Infrastructure/Repositories/CsvRepository.cs
 M SIMS.Tests/CsvRepositoryInterruptedWriteTests.cs
 M SIMS.Web/Controllers/HomeController.cs
 M SIMS.Web/Controllers/StudentsController.cs
 M SIMS.Web/Views/Home/Index.cshtml
?? Docs/Asm2/evidence/final/before-def002/
?? Docs/Asm2/evidence/final/before-def003/
?? Docs/Asm2/evidence/final/before-limits/
?? Docs/Asm2/evidence/final/before-p3/
?? Docs/Asm2/evidence/final/before-translation/
?? Docs/Asm2/evidence/final/before-viec4/
?? Docs/Asm2/evidence/final/coverage-report/SIMS.Web_RecentEnrollment.html
?? Docs/Asm2/evidence/screens.zip
?? Docs/Asm2/evidence/screens/final/BC00333-dashboard-admin.png
?? Docs/Asm2/evidence/screens/final/BC00333-dashboard-faculty.png
?? Docs/Asm2/evidence/screens/final/BC00333-dashboard-student.png
?? Docs/Asm2/evidence/screens/final/BC00333-github-actions.png
?? Docs/Asm2/evidence/screens/final/BC00333-test-terminal.png
?? SIMS.Tests/DashboardIntegrationTests.cs
?? SIMS.Tests/StudentEditDeleteIntegrationTests.cs
?? SIMS.Web/Models/RecentEnrollment.cs
```

</details>

## Kết quả test (11/12/2026 14:49)

Lệnh: `dotnet test SIMS.sln --settings coverlet.runsettings --collect:"XPlat Code Coverage"`. Output đầy đủ: [test-run.txt](screens/final2/test-run.txt).

| Tổng | Passed | Failed | Skipped |
|---|---|---|---|
| 417 | 417 | 0 | 0 |

- Thời gian: `dotnet test` báo `Duration: 29 s`; cả lệnh (gồm build) mất 54 giây. Exit code 0.
- Không có test lỗi.
- Output không chia nhóm Unit / Integration / Security / Performance (chỉ có một assembly `SIMS.Tests.dll`), nên không ghi số theo nhóm ở đây. Bảng dưới là số test theo lớp, đọc từ file TRX của chính lần chạy này.
- Output có cảnh báo NU1903: package AutoMapper 16.2.0 có lỗ hổng mức high (https://github.com/advisories/GHSA-6vhm-j9h7-f9gh, https://github.com/advisories/GHSA-gpwp-5797-mjff).

| Lớp test | Số test |
|---|---|
| AntiForgerySecurityTests | 4 |
| ApplicationDbContextIntegrationTests | 3 |
| AuthorizationMatrixTests | 36 |
| CachingStudentRepositoryTests | 3 |
| ConcurrentSearchTests | 1 |
| CourseServiceTests | 7 |
| CsvDataSeederTests | 3 |
| CsvExportInjectionIntegrationTests | 1 |
| CsvGenericRepositoryContractTests | 9 |
| CsvInjectionTests | 10 |
| CsvRepositoryInterruptedWriteTests | 5 |
| CsvRepositoryTests | 10 |
| CsvUnitOfWorkTests | 10 |
| DashboardIntegrationTests | 2 |
| DomainEntitiesTests | 7 |
| EfGenericRepositoryContractTests | 9 |
| EnrollmentObserverAndRulesTests | 6 |
| ExportFormatAndContentTypeTests | 4 |
| ExportIntegrityTests | 2 |
| ExportSecurityTests | 6 |
| FacultyOwnershipSecurityTests | 4 |
| FacultyServiceAndPortalAdditionalTests | 11 |
| GpaCpaDetailedCalculationTests | 3 |
| GpaStrategyTests | 3 |
| GradeImportServiceTests | 14 |
| GradingIntegrationTests | 10 |
| GradingStrategyTests | 39 |
| ImportCsvParserTests | 9 |
| ImportIntegrationTests | 5 |
| ImportStudentServiceTests | 25 |
| InMemoryRepositoryTests | 8 |
| LargeDatasetSeederTests | 4 |
| PagingIntegrationTests | 5 |
| PagingQueryServiceCsvTests | 33 |
| PagingQueryServiceTests | 20 |
| PagingRequestTests | 17 |
| PerformanceTests | 4 |
| RoleAccessIntegrationTests | 6 |
| SoftDeleteAndValidationTests | 4 |
| SoftDeleteRepositoryTests | 7 |
| StatisticsServiceTests | 8 |
| StatisticsSummaryTests | 14 |
| StudentCreateIntegrationTests | 1 |
| StudentEditDeleteIntegrationTests | 3 |
| StudentPortalEnrollmentScenariosTests | 5 |
| StudentServiceTests | 7 |
| TranscriptServiceTests | 2 |
| UnitTest1 | 1 |
| UserFactoryTests | 2 |
| WebApplicationIntegrationTests | 5 |

## Coverage

| Nguồn | Line | Branch |
|---|---|---|
| ReportGenerator `Summary.txt` | 84.1% (3031 / 3601) | 71% (1366 / 1922) |
| Cobertura XML (thuộc tính gốc) | 84.2% (3031 / 3601) | 71.1% (1383 / 1946) |

Hai nguồn đếm khác nhau một chút ở branch. Báo cáo Word đang dùng số của ReportGenerator. File: [Summary.txt](screens/final2/coverage-report/Summary.txt), [coverage.cobertura.xml](screens/final2/coverage.cobertura.xml).

## Ảnh trong screens/final2/

| File | Nội dung |
|---|---|
| BC00333-test-terminal-final.png | Cửa sổ console thật của lần chạy trên (1922x1030, có thanh tiêu đề cửa sổ; không theo viewport 1366x768) |
| BC00333-coverage-html-final.png | `coverage-report/index.html`, Edge headless, rộng 1366, toàn trang |
| BC00333-student-edit-before.png | Form Edit SE11111, Address = Da Nang |
| BC00333-student-edit-result.png | Danh sách sinh viên, thông báo "Student updated successfully!" (danh sách không có cột Address) |
| BC00333-student-edit-after.png | Mở lại form Edit, Address = Hue |

## Cách dựng dữ liệu mẫu

- App chạy local từ bản build Debug của working tree, `http://localhost:5187`, `Storage__Provider=SqlServer`, `Seed__LargeDataset__Enabled=false`.
- Dùng lại database LocalDB `SIMS_Shots_Final2` của lần chụp trước (seed mặc định, thêm sinh viên SE90001, môn SWE301 và một lượt đăng ký từ lần chụp đó; SE11111 đã có Address "Da Nang"). Không tạo database mới.
- Đăng nhập bằng tài khoản admin trong `DbInitializer`.
- Chỉ đổi Address. Sau khi chụp, truy vấn database cho SE11111 trả về `Hue`.

## Ghi chú

- Yêu cầu bị cắt ở cuối mục 3 (sau "có thông báo thành công:"), nên tên `student-edit-result` và ảnh `student-edit-after` là tự đặt/thêm để thấy dữ liệu đã đổi.
- Không git add/commit/push, không sửa mã nguồn hay test, không sửa file cũ trong `evidence/`. `dotnet test` và build có ghi vào `bin/`, `obj/` như bình thường.
