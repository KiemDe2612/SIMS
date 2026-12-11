# BC00688 - full set (as screens 01-25)

Captured from the running app with Playwright (Microsoft Edge), 1366 px wide, database `SIMSDb_BC00688`, theme colour `#7e22ce`. The import shots use a copy of students-100.csv with IDs renamed to EN... so the first import is real.

| File | URL | Port | Captured at |
|---|---|---|---|
| `01-login-page.png` | `http://localhost:5168/Identity/Account/Login` | 5168 | 2026-12-11 03:26:11 |
| `02-admin-dashboard.png` | `http://localhost:5168/` | 5168 | 2026-12-11 03:26:17 |
| `03-students-page-1.png` | `http://localhost:5168/Students` | 5168 | 2026-12-11 03:26:21 |
| `04-students-middle-page.png` | `http://localhost:5168/Students?page=250` | 5168 | 2026-12-11 03:26:24 |
| `05-students-page-2.png` | `http://localhost:5168/Students?page=2` | 5168 | 2026-12-11 03:26:28 |
| `06-students-search.png` | `http://localhost:5168/Students?q=LD0000&departmentId=&sort=id` | 5168 | 2026-12-11 03:26:36 |
| `07-students-sorted.png` | `http://localhost:5168/Students?sort=dob_desc` | 5168 | 2026-12-11 03:26:56 |
| `08-import-before.png` | `http://localhost:5168/Students/Import` | 5168 | 2026-12-11 03:26:59 |
| `09-import-after-first.png` | `http://localhost:5168/Students/Import` | 5168 | 2026-12-11 03:27:05 |
| `10-import-after-second.png` | `http://localhost:5168/Students/Import` | 5168 | 2026-12-11 03:27:10 |
| `10b-import-after-second-top.png` | `http://localhost:5168/Students/Import` | 5168 | 2026-12-11 03:27:13 |
| `11-import-broken-rows.png` | `http://localhost:5168/Students/Import` | 5168 | 2026-12-11 03:27:16 |
| `12-reports-index.png` | `http://localhost:5168/Reports` | 5168 | 2026-12-11 03:27:21 |
| `12b-reports-index-top.png` | `http://localhost:5168/Reports` | 5168 | 2026-12-11 03:27:24 |
| `13-reports-semester-spring-2026.png` | `http://localhost:5168/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd` | 5168 | 2026-12-11 03:27:50 |
| `14-reports-semester-scale-2.png` | `http://localhost:5168/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd&scale=LetterGradeStrategy` | 5168 | 2026-12-11 03:28:24 |
| `15-reports-course-statistics.png` | `http://localhost:5168/Reports/Course/02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5168 | 2026-12-11 03:28:26 |
| `16-faculty-courses.png` | `http://localhost:5168/Faculty` | 5168 | 2026-12-11 03:28:31 |
| `17-faculty-other-course-denied.png` | `http://localhost:5168/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FCourseGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5168 | 2026-12-11 03:28:34 |
| `18-faculty-other-course-import-denied.png` | `http://localhost:5168/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FImportGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5168 | 2026-12-11 03:28:37 |
| `19-faculty-own-course-grades.png` | `http://localhost:5168/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5168 | 2026-12-11 03:29:17 |
| `19b-faculty-own-course-grades-top.png` | `http://localhost:5168/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5168 | 2026-12-11 03:28:54 |
| `20-faculty-import-grades-before.png` | `http://localhost:5168/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5168 | 2026-12-11 03:28:42 |
| `21-faculty-import-grades-with-error.png` | `http://localhost:5168/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5168 | 2026-12-11 03:28:47 |
| `22-faculty-students-denied.png` | `http://localhost:5168/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5168 | 2026-12-11 03:28:39 |
| `23-student-dashboard.png` | `http://localhost:5168/` | 5168 | 2026-12-11 03:29:23 |
| `24-student-students-denied.png` | `http://localhost:5168/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5168 | 2026-12-11 03:29:26 |
| `25-student-reports-denied.png` | `http://localhost:5168/Identity/Account/AccessDenied?ReturnUrl=%2FReports%2FSemester` | 5168 | 2026-12-11 03:29:28 |
