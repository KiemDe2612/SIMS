# BC00698 - full set (as screens 01-25)

Captured from the running app with Playwright (Microsoft Edge), 1366 px wide, database `SIMSDb_BC00698`, theme colour `#c2410c`. The import shots use a copy of students-100.csv with IDs renamed to EN... so the first import is real.

| File | URL | Port | Captured at |
|---|---|---|---|
| `01-login-page.png` | `http://localhost:5169/Identity/Account/Login` | 5169 | 2026-12-11 03:22:08 |
| `02-admin-dashboard.png` | `http://localhost:5169/` | 5169 | 2026-12-11 03:22:13 |
| `03-students-page-1.png` | `http://localhost:5169/Students` | 5169 | 2026-12-11 03:22:16 |
| `04-students-middle-page.png` | `http://localhost:5169/Students?page=250` | 5169 | 2026-12-11 03:22:37 |
| `05-students-page-2.png` | `http://localhost:5169/Students?page=2` | 5169 | 2026-12-11 03:22:40 |
| `06-students-search.png` | `http://localhost:5169/Students?q=LD0000&departmentId=&sort=id` | 5169 | 2026-12-11 03:22:44 |
| `07-students-sorted.png` | `http://localhost:5169/Students?sort=dob_desc` | 5169 | 2026-12-11 03:22:47 |
| `08-import-before.png` | `http://localhost:5169/Students/Import` | 5169 | 2026-12-11 03:22:50 |
| `09-import-after-first.png` | `http://localhost:5169/Students/Import` | 5169 | 2026-12-11 03:22:56 |
| `10-import-after-second.png` | `http://localhost:5169/Students/Import` | 5169 | 2026-12-11 03:23:01 |
| `10b-import-after-second-top.png` | `http://localhost:5169/Students/Import` | 5169 | 2026-12-11 03:23:04 |
| `11-import-broken-rows.png` | `http://localhost:5169/Students/Import` | 5169 | 2026-12-11 03:23:08 |
| `12-reports-index.png` | `http://localhost:5169/Reports` | 5169 | 2026-12-11 03:23:13 |
| `12b-reports-index-top.png` | `http://localhost:5169/Reports` | 5169 | 2026-12-11 03:23:16 |
| `13-reports-semester-spring-2026.png` | `http://localhost:5169/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd` | 5169 | 2026-12-11 03:24:03 |
| `14-reports-semester-scale-2.png` | `http://localhost:5169/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd&scale=LetterGradeStrategy` | 5169 | 2026-12-11 03:24:15 |
| `15-reports-course-statistics.png` | `http://localhost:5169/Reports/Course/02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5169 | 2026-12-11 03:24:18 |
| `16-faculty-courses.png` | `http://localhost:5169/Faculty` | 5169 | 2026-12-11 03:24:37 |
| `17-faculty-other-course-denied.png` | `http://localhost:5169/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FCourseGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5169 | 2026-12-11 03:24:40 |
| `18-faculty-other-course-import-denied.png` | `http://localhost:5169/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FImportGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5169 | 2026-12-11 03:24:42 |
| `19-faculty-own-course-grades.png` | `http://localhost:5169/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5169 | 2026-12-11 03:25:22 |
| `19b-faculty-own-course-grades-top.png` | `http://localhost:5169/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5169 | 2026-12-11 03:25:11 |
| `20-faculty-import-grades-before.png` | `http://localhost:5169/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5169 | 2026-12-11 03:24:48 |
| `21-faculty-import-grades-with-error.png` | `http://localhost:5169/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5169 | 2026-12-11 03:24:52 |
| `22-faculty-students-denied.png` | `http://localhost:5169/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5169 | 2026-12-11 03:24:45 |
| `23-student-dashboard.png` | `http://localhost:5169/` | 5169 | 2026-12-11 03:25:29 |
| `24-student-students-denied.png` | `http://localhost:5169/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5169 | 2026-12-11 03:25:32 |
| `25-student-reports-denied.png` | `http://localhost:5169/Identity/Account/AccessDenied?ReturnUrl=%2FReports%2FSemester` | 5169 | 2026-12-11 03:25:35 |
