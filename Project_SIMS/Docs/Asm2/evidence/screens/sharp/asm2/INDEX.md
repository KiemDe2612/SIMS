# Asm 2 code screenshots (VS Code, light theme, 26 px font), code from commit 441d33f

| File | Source file | Lines | Commit | Taken at |
|---|---|---|---|---|
| BC00620-student-import-batch-flush.png | Project_SIMS/SIMS.Application/Services/Import/StudentImportService.cs | 62-71 | 441d33f | 2026-12-11 04:13 |
| BC00620-student-import-batch-trigger.png | Project_SIMS/SIMS.Application/Services/Import/StudentImportService.cs | 111-117 | 441d33f | 2026-12-11 04:13 |
| BC00620-csvparser-line-split.png | Project_SIMS/SIMS.Application/Services/Import/CsvParser.cs | 41-87 | 441d33f | 2026-12-11 04:13 |
| BC00698-grade-import.png | Project_SIMS/SIMS.Application/Services/Grading/GradeImportService.cs | 60-99 | 441d33f | 2026-12-11 04:13 |
| BC00698-statistics-service.png | Project_SIMS/SIMS.Application/Services/Grading/AcademicStatisticsService.cs | 41-86 | 441d33f | 2026-12-11 04:13 |
| BC00698-statistics-test.png | Project_SIMS/SIMS.Tests/StatisticsServiceTests.cs | 40-67 | 441d33f | 2026-12-11 04:13 |
| BC00688-csv-injection-test.png | Project_SIMS/SIMS.Tests/CsvInjectionTests.cs | 9-22 | 441d33f | 2026-12-11 04:13 |
| BC00688-security-test.png | Project_SIMS/SIMS.Tests/ExportSecurityTests.cs | 51-88 | 441d33f | 2026-12-11 04:13 |
| BC00688-csvexporter-escape.png | Project_SIMS/SIMS.Infrastructure/Exporters/CsvExporter.cs | 10-28 | 441d33f | 2026-12-11 04:13 |
| BC00333-studentqueryservice-count-and-page.png | Project_SIMS/SIMS.Persistence/Queries/StudentQueryService.cs | 21-73 | 441d33f | 2026-12-11 04:13 |
| BC00333-pagerequest.png | Project_SIMS/SIMS.Application/DTOs/Paging.cs | 3-18 | 441d33f | 2026-12-11 04:14 |
| BC00333-paging-boundary-test.png | Project_SIMS/SIMS.Tests/PagingQueryServiceTests.cs | 74-83 | 441d33f | 2026-12-11 04:14 |

Not captured: `CsvRepositoryIntegrationTests` (BC00620) does not exist in commit 441d33f.

## Added 2026-12-11 07:51

| File | Source file | Lines | Commit | Taken at |
|---|---|---|---|---|
| BC00333-csvrepository-atomic-save.png | Project_SIMS/SIMS.Infrastructure/Repositories/CsvRepository.cs | 153-167 | 441d33f | 2026-12-11 07:51 |
| BC00333-paging-search-integration-test.png | Project_SIMS/SIMS.Tests/PagingIntegrationTests.cs | 51-57 | 441d33f | 2026-12-11 07:51 |
| BC00620-csv-unitofwork-test.png | Project_SIMS/SIMS.Tests/CsvUnitOfWorkTests.cs | 34-43 | 441d33f | 2026-12-11 07:51 |

No new BC00698 image: the invalid-grade check (GradeImportService.cs lines 70-84) is already inside BC00698-grade-import.png (lines 60-99).

## Added 2026-12-11 09:46 (new tests; working tree = 441d33f + files not committed)

| File | Source file | Lines | Commit | Taken at |
|---|---|---|---|---|
| BC00333-concurrent-search-p95.png | Project_SIMS/SIMS.Tests/ConcurrentSearchTests.cs | 63-74 | 441d33f + uncommitted | 2026-12-11 09:46 |
| BC00333-csv-interrupted-write-test.png | Project_SIMS/SIMS.Tests/CsvRepositoryInterruptedWriteTests.cs | 51-83 | 441d33f + uncommitted | 2026-12-11 09:46 |
| BC00688-export-integrity-test.png | Project_SIMS/SIMS.Tests/ExportIntegrityTests.cs | 32-69 | 441d33f + uncommitted | 2026-12-11 09:46 |

## Application screenshots 2026-12-11 (headless Edge, http://localhost:5187, throwaway LocalDB database with seed data; 441d33f + uncommitted)

| File | What it shows | Signed in as | Taken at |
|---|---|---|---|
| BC00333-login.png | Login page | not signed in | 2026-12-11 10:29 |
| BC00333-login-wrong-password.png | Wrong password message | admin e-mail, wrong password | 2026-12-11 10:29 |
| BC00333-dashboard-admin.png | Dashboard | Administrator | 2026-12-11 10:31 |
| BC00333-dashboard-student.png | Dashboard | Student | 2026-12-11 10:31 |
| BC00333-dashboard-faculty.png | Dashboard | Faculty | 2026-12-11 10:31 |
| BC00333-admin-student-create-form.png | Add student, filled form | Administrator | 2026-12-11 10:29 |
| BC00333-admin-student-create-result.png | Add student succeeded (after the DEF-003 fix) | Administrator | 2026-12-11 (retaken) |
| BC00333-admin-student-create-result-before-fix.png | Before the fix: Email field is required (DEF-003) | Administrator | 2026-12-11 |
| BC00333-admin-student-edit-form.png | Edit student, filled form | Administrator | 2026-12-11 10:30 |
| BC00333-admin-student-edit-result.png | Edit student succeeded | Administrator | 2026-12-11 10:30 |
| BC00333-admin-courses.png | Course management list | Administrator | 2026-12-11 10:30 |
| BC00333-admin-course-create-form.png | Add course, filled form | Administrator | 2026-12-11 10:30 |
| BC00333-admin-course-create-result.png | Add course succeeded | Administrator | 2026-12-11 10:30 |
| BC00333-student-registration.png | Course registration before enrolling | Student | 2026-12-11 10:30 |
| BC00333-student-registration-after-enrol.png | Enrolment succeeded | Student | 2026-12-11 10:30 |
| BC00333-access-denied-student-opens-admin-page.png | Access denied on /Students | Student | 2026-12-11 10:30 |
