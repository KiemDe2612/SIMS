# Ma trận test theo Service / Repository / Controller

Commit `441d33f` cộng 5 file test mới và bản sửa DEF-002, DEF-003 chưa commit, lần chạy 410 test (410 đạt). Mỗi lớp test được chạy riêng có coverage; một lớp test được ghi vào ô khi nó thực sự chạy qua ít nhất một dòng (ngoài constructor) của lớp đó. Chạy qua không có nghĩa là mọi phương thức đã được kiểm (xem `coverage-analysis.md`).

| Class | UnitTest | IntegrationTest | SecurityTest | PerfTest |
|---|---|---|---|---|
| CoursesController | — | PagingIntegrationTests | AuthorizationMatrixTests | — |
| FacultyController | — | GradingIntegrationTests, RoleAccessIntegrationTests | AuthorizationMatrixTests, FacultyOwnershipSecurityTests | — |
| HomeController | WebApplicationIntegrationTests | — | AuthorizationMatrixTests | — |
| ReportsController | — | GradingIntegrationTests | — | — |
| StudentPortalController | — | — | AuthorizationMatrixTests | — |
| StudentsController | — | ExportIntegrityTests, ImportIntegrationTests, PagingIntegrationTests, RoleAccessIntegrationTests, StudentCreateIntegrationTests | AuthorizationMatrixTests, CsvExportInjectionIntegrationTests | ConcurrentSearchTests |
| CachingStudentRepository | CachingStudentRepositoryTests, WebApplicationIntegrationTests | ExportIntegrityTests, GradingIntegrationTests, ImportIntegrationTests, StudentCreateIntegrationTests | AuthorizationMatrixTests, CsvExportInjectionIntegrationTests, FacultyOwnershipSecurityTests | — |
| CsvRepository | CsvDataSeederTests, CsvGenericRepositoryContractTests, CsvRepositoryInterruptedWriteTests, CsvRepositoryTests, CsvUnitOfWorkTests, PagingQueryServiceCsvTests, SoftDeleteRepositoryTests, WebApplicationIntegrationTests | — | — | — |
| GenericRepository | EfGenericRepositoryContractTests, WebApplicationIntegrationTests | ExportIntegrityTests, GradingIntegrationTests, ImportIntegrationTests, PagingIntegrationTests, RoleAccessIntegrationTests, StudentCreateIntegrationTests | AuthorizationMatrixTests, CsvExportInjectionIntegrationTests, FacultyOwnershipSecurityTests | ConcurrentSearchTests |
| SoftDeleteRepository | CsvDataSeederTests, CsvGenericRepositoryContractTests, CsvUnitOfWorkTests, PagingQueryServiceCsvTests, SoftDeleteRepositoryTests, WebApplicationIntegrationTests | — | — | — |
| AcademicStatisticsService | StatisticsServiceTests | GradingIntegrationTests | — | — |
| CourseQueryService | PagingQueryServiceTests | PagingIntegrationTests | AuthorizationMatrixTests | PerformanceTests |
| CourseService | CourseServiceTests, SoftDeleteAndValidationTests | PagingIntegrationTests | AuthorizationMatrixTests | — |
| ExportService | ExportFormatAndContentTypeTests | ExportIntegrityTests | CsvExportInjectionIntegrationTests, ExportSecurityTests | — |
| FacultyService | FacultyServiceAndPortalAdditionalTests | GradingIntegrationTests, RoleAccessIntegrationTests | AuthorizationMatrixTests, FacultyOwnershipSecurityTests | — |
| GradeImportService | GradeImportServiceTests | GradingIntegrationTests | — | — |
| RepositoryCourseQueryService | PagingQueryServiceCsvTests | — | — | — |
| RepositoryStudentQueryService | PagingQueryServiceCsvTests | — | — | — |
| StudentImportService | ImportStudentServiceTests | ImportIntegrationTests | — | PerformanceTests |
| StudentPortalService | EnrollmentObserverAndRulesTests, FacultyServiceAndPortalAdditionalTests, StudentPortalEnrollmentScenariosTests | — | AuthorizationMatrixTests | — |
| StudentQueryService | PagingQueryServiceTests | PagingIntegrationTests, RoleAccessIntegrationTests | AuthorizationMatrixTests | ConcurrentSearchTests, PerformanceTests |
| StudentService | SoftDeleteAndValidationTests, StudentServiceTests | PagingIntegrationTests, RoleAccessIntegrationTests, StudentCreateIntegrationTests | AuthorizationMatrixTests | ConcurrentSearchTests |
| TranscriptService | GpaCpaDetailedCalculationTests, GpaStrategyTests, TranscriptServiceTests | — | — | — |

## Lớp chưa có test nào

- Không có (mọi lớp trên đều được ít nhất một lớp test chạy qua).
